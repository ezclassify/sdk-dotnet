using System;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace EzClassify.Tests;

/// <summary>
/// A 307 or 308 repeats the request and its body, so a client that followed one
/// on the decision route would record the same decision twice. The client that
/// owns its transport refuses redirects; these tests run it against a real
/// listener, the only way to see whether the platform handler follows one.
/// </summary>
public class RedirectRefusalTests
{
    private static readonly GuideActor Reviewer = new("jrivera@agency.example", "J. Rivera, Program Analyst");

    // Serves the connect-time description normally and redirects everything
    // else, recording every request that reaches it.
    private sealed class RedirectingRuntime : HttpMessageHandler
    {
        private readonly HttpStatusCode _status;
        private readonly bool _redirectEverything;
        public ConcurrentQueue<string> Requests { get; } = new();

        public RedirectingRuntime(HttpStatusCode status, bool redirectEverything = false)
        {
            _status = status;
            _redirectEverything = redirectEverything;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var path = request.RequestUri!.AbsolutePath;
            Requests.Enqueue($"{request.Method} {path}");
            HttpResponseMessage response;
            if (_redirectEverything || path.Contains("/document/") || path.StartsWith("/elsewhere", StringComparison.Ordinal))
            {
                response = new HttpResponseMessage(_status);
                response.Headers.Location = new Uri("/elsewhere" + path, UriKind.Relative);
            }
            else
            {
                response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(ContextProbe.Body, System.Text.Encoding.UTF8, "application/json"),
                };
                response.Headers.TryAddWithoutValidation("X-EzClassify-Resolved-Version", "1.0.0");
            }
            return Task.FromResult(response);
        }
    }

    [Theory]
    [InlineData(HttpStatusCode.TemporaryRedirect)]
    [InlineData(HttpStatusCode.PermanentRedirect)]
    public async Task Decide_OnTheOwnedTransportSendsOnceAndRefusesARedirect(HttpStatusCode status)
    {
        var runtime = new RedirectingRuntime(status);
        await using var server = WireLoopbackServer.Start(runtime);
        using var client = await EzClassifyClient.ConnectAsync(server.Url, "acme-marking", "1.0.0");
        var before = runtime.Requests.Count;

        var error = await Assert.ThrowsAsync<EzClassifyClientException>(() => client.Document!.DecideAsync(
            "text", new GuideFindingDetermination("sha256:finding", GuideFindingDecision.Accepted), Reviewer));

        Assert.Equal((int)status, error.StatusCode);
        Assert.Contains("redirect", error.Message);
        Assert.Equal(
            new[] { "POST /v1/ctx/acme-marking/1.0.0/document/decision" },
            runtime.Requests.ToArray()[before..]);
    }

    [Fact]
    public async Task Connect_OnTheOwnedTransportRefusesARedirectedDescription()
    {
        var runtime = new RedirectingRuntime(HttpStatusCode.Found, redirectEverything: true);
        await using var server = WireLoopbackServer.Start(runtime);

        var error = await Assert.ThrowsAsync<EzClassifyClientException>(
            () => EzClassifyClient.ConnectAsync(server.Url, "acme-marking", "1.0.0"));

        Assert.Equal(302, error.StatusCode);
        Assert.Single(runtime.Requests);
    }

    [Fact]
    public async Task Decide_OnASuppliedTransportReportsTheRedirectItIsGiven()
    {
        var runtime = new RedirectingRuntime(HttpStatusCode.TemporaryRedirect);
        using var http = new HttpClient(runtime) { BaseAddress = new Uri("http://localhost:8080") };
        using var client = await EzClassifyClient.ConnectAsync(http, "acme-marking", "1.0.0");

        var error = await Assert.ThrowsAsync<EzClassifyClientException>(() => client.Document!.DecideAsync(
            "text", new GuideFindingDetermination("sha256:finding", GuideFindingDecision.Accepted), Reviewer));

        Assert.Equal(307, error.StatusCode);
        Assert.Single(runtime.Requests, request => request.Contains("/document/decision"));
    }
}
