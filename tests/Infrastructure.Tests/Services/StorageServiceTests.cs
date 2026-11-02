using Amazon.S3;
using Amazon.S3.Model;
using Infrastructure.Services;
using TestSupport;

namespace Infrastructure.Tests.Services;

public class StorageServiceTests
{
    private readonly Mock<IAmazonS3> _s3 = new();

    private StorageService Create(string serviceUrl = "https://storage.local/")
        => new(_s3.Object, TestConfiguration.Create(("Storage:ServiceUrl", serviceUrl)));

    [Fact]
    public async Task Signed_upload_url_uses_bucket_key_and_put_for_fifteen_minutes()
    {
        _s3.Setup(x => x.GetPreSignedURL(It.IsAny<GetPreSignedUrlRequest>()))
            .Returns("https://storage.local/bucket/key?signature=abc");

        var url = await Create().GetSignedUploadUrl("bucket", "folder/file.png");

        url.Should().Be("https://storage.local/bucket/key?signature=abc");
        _s3.Verify(x => x.GetPreSignedURL(It.Is<GetPreSignedUrlRequest>(r =>
            r.BucketName == "bucket" &&
            r.Key == "folder/file.png" &&
            r.Verb == HttpVerb.PUT &&
            r.Expires > DateTime.UtcNow.AddMinutes(13) &&
            r.Expires <= DateTime.UtcNow.AddMinutes(16))), Times.Once);
    }

    [Fact]
    public void Public_url_is_path_style_and_trims_trailing_slash_from_configuration()
    {
        Create().GetPublicUrl("bucket", "folder/file.png")
            .Should().Be("https://storage.local/bucket/folder/file.png");
    }

    [Fact]
    public void Missing_service_url_fails_with_a_clear_configuration_error()
    {
        var act = () => new StorageService(_s3.Object, TestConfiguration.Create());

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Storage:ServiceUrl*");
    }

    [Fact]
    public async Task Delete_image_extracts_bucket_and_url_decoded_key()
    {
        var service = Create();
        _s3.Setup(x => x.DeleteObjectAsync(It.IsAny<DeleteObjectRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new DeleteObjectResponse());

        await service.DeleteImageAsync("https://storage.local/bucket/folder/file%20name.png", TestContext.Current.CancellationToken);

        _s3.Verify(x => x.DeleteObjectAsync(It.Is<DeleteObjectRequest>(r =>
            r.BucketName == "bucket" &&
            r.Key == "folder/file name.png"), TestContext.Current.CancellationToken), Times.Once);
    }

    [Fact]
    public async Task Delete_image_with_empty_url_does_nothing()
    {
        await Create().DeleteImageAsync(" ", TestContext.Current.CancellationToken);

        _s3.Verify(x => x.DeleteObjectAsync(It.IsAny<DeleteObjectRequest>(), TestContext.Current.CancellationToken), Times.Never);
    }

    [Fact]
    public async Task Delete_image_rejects_urls_without_a_key()
    {
        var act = () => Create().DeleteImageAsync("https://storage.local/bucket", TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<ArgumentException>();
    }
}
