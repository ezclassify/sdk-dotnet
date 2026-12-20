using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace EzClassify.Tests;

// A handler that never answers. HttpClient turns its own timeout into a
// cancellation, which is the shape the transport has to tell apart from a
// caller-requested cancellation.
internal sealed class NeverRespondingHandler : HttpMessageHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(false);
        throw new InvalidOperationException("unreachable");
    }
}

public class ClientTransportFailureTests
{
    [Fact]
    public async Task RequestTimeout_IsReportedAsClientException()
    {
        using var http = new HttpClient(new NeverRespondingHandler())
        {
            BaseAddress = new Uri("http://localhost:8080/"),
            Timeout = TimeSpan.FromMilliseconds(50),
        };
        using var client = new EzClassifyClient(http);

        var error = await Assert.ThrowsAsync<EzClassifyClientException>(() => client.PingAsync());

        Assert.Contains("timed out", error.Message, StringComparison.OrdinalIgnoreCase);
        Assert.IsType<TimeoutException>(error.InnerException);
    }

    [Fact]
    public async Task CallerCancellation_StaysCancellation()
    {
        using var http = new HttpClient(new NeverRespondingHandler())
        { BaseAddress = new Uri("http://localhost:8080/") };
        using var client = new EzClassifyClient(http);
        using var cts = new CancellationTokenSource();
        cts.CancelAfter(TimeSpan.FromMilliseconds(50));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => client.PingAsync(cts.Token));
    }

    [Fact]
    public async Task ErrorMessage_CarriesServerCodeNotTheWholeBody()
    {
        var body = """{"code":"ACCESS_DENIED","message":"Subject attributes insufficient.","echoedInput":"the entire submitted document text"}""";
        using var http = new HttpClient(new MockHttpHandler(body, HttpStatusCode.Forbidden))
        { BaseAddress = new Uri("http://localhost:8080/") };
        using var client = new EzClassifyClient(http);

        var error = await Assert.ThrowsAsync<EzClassifyClientException>(() => client.PingAsync());

        Assert.Equal("ACCESS_DENIED", error.Code);
        Assert.Equal("Subject attributes insufficient.", error.Message);
        Assert.DoesNotContain("the entire submitted document text", error.Message);
        Assert.Equal(body, error.ResponseBody);
    }

    [Fact]
    public async Task ErrorMessage_FallsBackToATruncatedBodyWhenTheServerSendsNoCode()
    {
        var body = new string('x', 500);
        using var http = new HttpClient(new MockHttpHandler(body, HttpStatusCode.BadGateway))
        { BaseAddress = new Uri("http://localhost:8080/") };
        using var client = new EzClassifyClient(http);

        var error = await Assert.ThrowsAsync<EzClassifyClientException>(() => client.PingAsync());

        Assert.Contains("truncated", error.Message);
        Assert.True(error.Message.Length < body.Length);
        Assert.Equal(body, error.ResponseBody);
    }

    [Fact]
    public async Task ConnectAsync_RejectsAnEmptyContextId()
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => EzClassifyClient.ConnectAsync("http://localhost:8080", "", null));
    }

    // The refusals a caller branches on are told apart by status and code, the
    // way the contract declares them, and a status or code alone does not make
    // one: a 413 without a code and a 400 the engine did not raise stay Other.
    [Theory]
    [InlineData(400, """{"message":"Invalid input.","code":"INVALID_INPUT","detail":{"field":"/text"}}""", EzClassifyClientErrorKind.InvalidInput, null)]
    [InlineData(400, """{"message":"An unfamiliar failure.","code":"NEW_FAILURE"}""", EzClassifyClientErrorKind.Other, null)]
    [InlineData(413, """{"message":"Too big.","code":"BODY_LIMIT"}""", EzClassifyClientErrorKind.BodyLimit, null)]
    [InlineData(413, """{"message":"Limit reached.","code":"WORK_LIMIT","detail":{"limit":"sweep"}}""", EzClassifyClientErrorKind.WorkLimit, "sweep")]
    [InlineData(413, """{"message":"Limit reached.","code":"WORK_LIMIT","detail":{"limit":"newer-limit"}}""", EzClassifyClientErrorKind.WorkLimit, "newer-limit")]
    [InlineData(413, """{"message":"Limit reached.","code":"WORK_LIMIT"}""", EzClassifyClientErrorKind.WorkLimit, null)]
    [InlineData(413, """{"message":"Too big.","code":"NEW_LIMIT"}""", EzClassifyClientErrorKind.Other, null)]
    [InlineData(503, """{"message":"The service is busy.","code":"UNAVAILABLE"}""", EzClassifyClientErrorKind.Unavailable, null)]
    [InlineData(504, """{"message":"Request timed out.","code":"TIMEOUT"}""", EzClassifyClientErrorKind.Timeout, null)]
    [InlineData(500, """{"message":"Unknown failure.","code":"NEW_FAILURE"}""", EzClassifyClientErrorKind.Other, null)]
    public async Task RefusalsCarryTheirKindAndTheWorkLimitReached(int status, string body, EzClassifyClientErrorKind kind, string? workLimit)
    {
        using var http = new HttpClient(new MockHttpHandler(body, (HttpStatusCode)status))
        { BaseAddress = new Uri("http://localhost:8080/") };
        using var client = new EzClassifyClient(http);

        var error = await Assert.ThrowsAsync<EzClassifyClientException>(() => client.PingAsync());

        Assert.Equal(status, error.StatusCode);
        Assert.Equal(kind, error.Kind);
        Assert.Equal(workLimit, error.WorkLimit?.ToWire());
        if (workLimit == "sweep") Assert.Equal(RecognitionLimit.Sweep, error.WorkLimit);
    }

    [Fact]
    public async Task TheClientsOwnTimeoutIsNotTheServersDeadline()
    {
        using var http = new HttpClient(new NeverRespondingHandler())
        {
            BaseAddress = new Uri("http://localhost:8080/"),
            Timeout = TimeSpan.FromMilliseconds(50),
        };
        using var client = new EzClassifyClient(http);

        var error = await Assert.ThrowsAsync<EzClassifyClientException>(() => client.PingAsync());

        Assert.Equal(EzClassifyClientErrorKind.Other, error.Kind);
        Assert.Null(error.StatusCode);
    }
}

public class ClientBaseUrlGuardTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_RejectsAnUnusableBaseUrl(string baseUrl)
    {
        var error = Assert.Throws<ArgumentException>(() => new EzClassifyClient(baseUrl));
        Assert.Equal("baseUrl", error.ParamName);
    }

    [Fact]
    public void Constructor_RejectsANullBaseUrl()
    {
        Assert.Throws<ArgumentException>(() => new EzClassifyClient((string)null!));
    }

    [Fact]
    public async Task ConnectAsync_RejectsAnUnusableBaseUrl()
    {
        var error = await Assert.ThrowsAsync<ArgumentException>(
            () => EzClassifyClient.ConnectAsync("", "ctx", null));
        Assert.Equal("baseUrl", error.ParamName);
    }
}
