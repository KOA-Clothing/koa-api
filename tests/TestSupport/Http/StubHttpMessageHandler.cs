using System.Net;
using System.Text;

namespace TestSupport.Http;

/// <summary>
/// Small <see cref="HttpMessageHandler"/> stub that records requests and bodies.
/// </summary>
public sealed class StubHttpMessageHandler : HttpMessageHandler
{
    private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _handler;

    public StubHttpMessageHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler)
    {
        _handler = handler;
    }

    public List<HttpRequestMessage> Requests { get; } = [];
    public List<string> RequestBodies { get; } = [];

    public static StubHttpMessageHandler Returning(HttpStatusCode statusCode, string? content = null)
        => new((_, _) => Task.FromResult(new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(content ?? string.Empty, Encoding.UTF8, "application/json")
        }));

    public static StubHttpMessageHandler Throwing(Exception exception)
        => new((_, _) => Task.FromException<HttpResponseMessage>(exception));

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        Requests.Add(request);
        RequestBodies.Add(request.Content is null
            ? string.Empty
            : await request.Content.ReadAsStringAsync(cancellationToken));

        return await _handler(request, cancellationToken);
    }
}
