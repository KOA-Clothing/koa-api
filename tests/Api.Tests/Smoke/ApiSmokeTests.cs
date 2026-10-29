using System.Net;
using System.Net.Http.Json;
using Application.Users.Commands.CreateAddress;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Api.Tests.Smoke;

[Collection(ApiCollection.Name)]
public class ApiSmokeTests
{
    private readonly ApiFactory _factory;
    private readonly HttpClient _client;

    public ApiSmokeTests(ApiFactory factory)
    {
        _factory = factory;
        _client = factory.Client;
    }

    [Fact]
    public void Command_validators_are_registered()
    {
        using var scope = _factory.Services.CreateScope();

        scope.ServiceProvider
            .GetServices<IValidator<CreateAddressCommand>>()
            .Should().NotBeEmpty();
    }

    [Fact]
    public async Task Protected_endpoint_returns_401_without_a_token()
    {
        using var response = await _client.GetAsync(
            "/api/v1/users/addresses/all",
            TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Storage_endpoint_returns_401_without_a_token()
    {
        using var response = await _client.PostAsync(
            "/api/v1/storage/upload-url",
            JsonContent.Create(new { fileName = "photo.png", folder = "products" }),
            TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Swagger_is_served_in_development()
    {
        using var response = await _client.GetAsync(
            "/swagger/index.html",
            TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Root_redirects_to_swagger()
    {
        using var response = await _client.GetAsync(
            "/",
            TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location.Should().NotBeNull();
        response.Headers.Location!.OriginalString.Should().Be("/swagger/index.html");
    }
}
