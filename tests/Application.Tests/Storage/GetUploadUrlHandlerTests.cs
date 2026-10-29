using Application.Storage.Queries.GetUploadUrl;
using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using TestSupport;
using TestSupport.Fakes;

namespace Application.Tests.Storage;

public class GetUploadUrlHandlerTests
{
    private readonly FakeUserContext _userContext = new();
    private readonly Mock<IStorageService> _storage = new();
    private readonly FakeAuditLogRepository _audit = new();

    public GetUploadUrlHandlerTests()
    {
        _storage.Setup(x => x.GetSignedUploadUrl(It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync("https://storage.local/signed");
        _storage.Setup(x => x.GetPublicUrl(It.IsAny<string>(), It.IsAny<string>()))
            .Returns("https://storage.local/public");
    }

    private GetUploadUrlHandler Handler(string? bucketName = null)
    {
        var config = TestConfiguration.Create(
            ("Storage:BucketName", bucketName ?? "test-bucket"),
            ("Storage:ServiceUrl", "https://storage.local"));

        return new GetUploadUrlHandler(_storage.Object, config, _audit, _userContext);
    }

    [Fact]
    public async Task Unauthenticated_request_is_rejected()
    {
        _userContext.Anonymous();

        var result = await Handler().Handle(new GetUploadUrlQuery("photo.png", "products"), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.Unauthorized);
        _storage.VerifyNoOtherCalls();
        _audit.Logs.Should().BeEmpty();
    }

    [Fact]
    public async Task Missing_file_name_is_rejected()
    {
        var result = await Handler().Handle(new GetUploadUrlQuery("   ", "products"), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.BadRequest);
        _storage.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("malware.exe")]
    [InlineData("script.js")]
    [InlineData("archive.zip")]
    [InlineData("no-extension")]
    public async Task Disallowed_file_extensions_are_rejected(string fileName)
    {
        var result = await Handler().Handle(new GetUploadUrlQuery(fileName, "products"), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.BadRequest);
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Configured_bucket_is_used_for_both_urls()
    {
        var result = await Handler("koa-test-images")
            .Handle(new GetUploadUrlQuery("photo.png", "products"), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        _storage.Verify(x => x.GetSignedUploadUrl("koa-test-images", It.IsAny<string>()), Times.Once);
        _storage.Verify(x => x.GetPublicUrl("koa-test-images", It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task Missing_bucket_configuration_falls_back_to_default_bucket()
    {
        var config = TestConfiguration.Create(("Storage:ServiceUrl", "https://storage.local"));
        var handler = new GetUploadUrlHandler(_storage.Object, config, _audit, _userContext);

        var result = await handler.Handle(new GetUploadUrlQuery("photo.png", "products"), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        _storage.Verify(x => x.GetSignedUploadUrl("koa-images", It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task Folder_is_normalised_and_extension_is_lowercased()
    {
        var result = await Handler().Handle(new GetUploadUrlQuery("Photo.PNG", "/products/"), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data!.FilePath.Should().StartWith("products/");
        result.Data.FilePath.Should().EndWith(".png");
        result.Data.FilePath.Should().NotContain("//");
        result.Data.FilePath.Should().NotStartWith("/");
        _storage.Verify(x => x.GetSignedUploadUrl("test-bucket", result.Data.FilePath), Times.Once);
    }

    [Theory]
    [InlineData("../secrets")]
    [InlineData("products/../../etc")]
    [InlineData("products\\..\\windows")]
    public async Task Path_traversal_in_folder_is_rejected(string folder)
    {
        var result = await Handler().Handle(new GetUploadUrlQuery("photo.png", folder), CancellationToken.None);

        result.ErrorCode.Should().Be(ErrorCodes.BadRequest);
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Issued_url_is_audited_with_bucket_and_paths()
    {
        var result = await Handler("audit-bucket")
            .Handle(new GetUploadUrlQuery("photo.png", "products"), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        _audit.Logs.Should().ContainSingle();
        _audit.Logs[0].Action.Should().Be(AuditLogActions.UploadUrlIssued);
        _audit.Logs[0].ClerkUserId.Should().Be(_userContext.ClerkUserId);
        _audit.Logs[0].Values.Should().Contain("audit-bucket");
        _audit.Logs[0].Values.Should().Contain(result.Data!.FilePath);
    }
}
