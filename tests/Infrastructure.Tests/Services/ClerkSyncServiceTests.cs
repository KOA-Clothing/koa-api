using System.Net;
using Infrastructure.Services;
using TestSupport;
using TestSupport.Http;

namespace Infrastructure.Tests.Services;

public class ClerkSyncServiceTests
{
    private static (ClerkSyncService Service, HttpClient Client, StubHttpMessageHandler Handler) Create(
        HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        var handler = StubHttpMessageHandler.Returning(statusCode);
        var client = new HttpClient(handler);
        var config = TestConfiguration.Create(("Clerk:SecretKey", "sk_test_secret"));

        return (new ClerkSyncService(client, config), client, handler);
    }

    [Fact]
    public async Task Set_user_metadata_patches_clerk_with_lowercased_role()
    {
        var (service, client, handler) = Create();

        await service.SetUserMetadataAsync("user_clerk_1", "Customer", onboardingStatus: false, TestContext.Current.CancellationToken);

        handler.Requests.Should().ContainSingle();
        handler.Requests[0].Method.Should().Be(HttpMethod.Patch);
        handler.Requests[0].RequestUri!.ToString().Should().Be("https://api.clerk.com/v1/users/user_clerk_1/metadata");
        client.DefaultRequestHeaders.Authorization!.Scheme.Should().Be("Bearer");
        client.DefaultRequestHeaders.Authorization.Parameter.Should().Be("sk_test_secret");

        handler.RequestBodies[0].Should().Contain("\"role\":\"customer\"");
        handler.RequestBodies[0].Should().Contain("\"onboarding_complete\":false");
    }

    [Fact]
    public async Task Update_user_profile_patches_the_user_record()
    {
        var (service, _, handler) = Create();

        await service.UpdateUserProfileAsync("user_clerk_1", "Ada", "Lovelace", TestContext.Current.CancellationToken);

        handler.Requests[0].Method.Should().Be(HttpMethod.Patch);
        handler.Requests[0].RequestUri!.ToString().Should().Be("https://api.clerk.com/v1/users/user_clerk_1");
        handler.RequestBodies[0].Should().Contain("\"first_name\":\"Ada\"");
        handler.RequestBodies[0].Should().Contain("\"last_name\":\"Lovelace\"");
    }

    [Fact]
    public async Task Update_password_patches_the_user_record()
    {
        var (service, _, handler) = Create();

        await service.UpdatePasswordAsync("user_clerk_1", "S3cret!", TestContext.Current.CancellationToken);

        handler.Requests[0].Method.Should().Be(HttpMethod.Patch);
        handler.Requests[0].RequestUri!.ToString().Should().Be("https://api.clerk.com/v1/users/user_clerk_1");
        handler.RequestBodies[0].Should().Contain("\"password\":\"S3cret!\"");
    }

    [Fact]
    public async Task Non_success_response_throws()
    {
        var (service, _, _) = Create(HttpStatusCode.InternalServerError);

        var act = () => service.UpdateUserProfileAsync("user_clerk_1", "Ada", "Lovelace");

        await act.Should().ThrowAsync<HttpRequestException>();
    }
}
