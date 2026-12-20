# EzClassify.Rest.Client

.NET client library for the EzClassify REST API, installed as a NuGet package. It is a classification marking parser, validator and rollup with need-to-know access checks: it validates security markings and sensitivity labels, rolls up input markings, and checks who may access a marked document. It works with IC Classification and Control Markings (CAPCO), Controlled Unclassified Information (CUI), Traffic Light Protocol (TLP) 2.0, Common Vulnerability Scoring System (CVSS), or marking rules you write yourself. It needs a running EzClassify runtime. The free developer runtime includes TLP 2.0, CVSS and demo subsets of CAPCO and CUI; the full CAPCO and CUI schemes are licensed content.

The one package holds the client, the wire models and the response parsers, uses no third-party HTTP stack, and contains no engine or scheme content.

## Install

```
dotnet add package EzClassify.Rest.Client
```

## Quick start

Start the free developer runtime. It is one container that serves the built-in Contexts, such as `capco-demo` and `cedar-valley`, over real HTTP, with no license, credentials or account.

```sh
docker run --rm -p 3000:8080 ghcr.io/ezclassify/dev
```

Then connect with the normal client. The Context is `cedar-valley`, version `1.0.0`, and the runtime asks for no credentials.

```csharp
using EzClassify;

using var ctx = await EzClassifyClient.ConnectAsync(
    "http://localhost:3000", "cedar-valley", "1.0.0");

var result = (await ctx.Scheme!.ProcessAsync("INTERNAL")).Result;
Console.WriteLine($"{result.Rendered} valid={result.Valid}");

var decision = (await ctx.Access!.CheckAsync("CONFIDENTIAL", "{}")).Result;
Console.WriteLine($"granted={decision.Granted}");
```

```text
INTERNAL valid=True
granted=False
```

`cedar-valley` is a fictional school district policy for teaching, so use synthetic markings with it. `GET /v1/ctx` on the runtime lists every built-in Context.

### Validate, roll up and check access

The `capco-demo` Context on the developer runtime is a demo subset of CAPCO. It validates a marking, rolls several markings up into one overall marking, and checks access for a user. The guides and access rules in it are notional demo content.

```csharp
using EzClassify;

using var ctx = await EzClassifyClient.ConnectAsync(
    "http://localhost:3000", "capco-demo", "1.0.0");

var read = (await ctx.Scheme!.ValidateAsync("SECRET//NOFORN")).Result;
Console.WriteLine($"{read.Rendered} valid={read.Valid}");

var overall = (await ctx.Scheme.AggregateAsync(new[]
{
    "SECRET//REL TO USA, GBR, CAN",
    "CONFIDENTIAL//REL TO USA, GBR",
    "UNCLASSIFIED",
})).Result;
Console.WriteLine(overall.Rendered);

var decision = (await ctx.Access!.CheckAsync(
    "SECRET//NOFORN", """{"clearance":"SECRET","nationality":"GBR"}""")).Result;
Console.WriteLine($"granted={decision.Granted}");
foreach (var rule in decision.Rules)
    if (rule.Outcome != AccessRuleOutcome.NotApplicable)
        Console.WriteLine($"  {rule.Name}: {rule.Outcome}");
```

```text
SECRET//NOFORN valid=True
SECRET//REL TO USA, GBR
granted=False
  Clearance level: granted
  NOFORN: USA nationality claim required (demo): denied
  Foreign disclosure: USA, or named on the REL TO or DISPLAY ONLY list (demo): denied
```

The reader meets the clearance level. The demo policy denies access because the reader has a GBR nationality claim and the document carries NOFORN with no foreign release authorization.

## Swap to your runtime

Change the base URL and supply the tokens your runtime administrator issued. The calls stay the same.

```csharp
using EzClassify;

// Supplied by the runtime administrator; keep tokens out of source control.
var credentials = new RestClientCredentials(
    Environment.GetEnvironmentVariable("EZC_ACCESS_TOKEN")
        ?? throw new InvalidOperationException("Set EZC_ACCESS_TOKEN."),
    Environment.GetEnvironmentVariable("EZC_CONTEXT_TOKEN")
        ?? throw new InvalidOperationException("Set EZC_CONTEXT_TOKEN."));
var baseUrl = Environment.GetEnvironmentVariable("EZC_API_URL")
    ?? throw new InvalidOperationException("Set EZC_API_URL.");

// Root client: health and Context discovery.
using var root = new EzClassifyClient(baseUrl, credentials);
var ping = await root.PingAsync();

// Bound client: operations run against one immutable Context version.
using var ctx = await EzClassifyClient.ConnectAsync(
    baseUrl, "your-context-id", "1.0.0", credentials);
var result = (await ctx.Scheme!.ProcessAsync("your marking")).Result;
Console.WriteLine($"{result.Rendered} {result.Valid}");
```

To name your application in the runtime's usage counts, pass the id it is registered under as the third argument:

```csharp
var credentials = new RestClientCredentials(accessToken, contextToken, applicationId: "case-intake-portal");
```

An id is 1 to 128 printable ASCII characters (0x21 to 0x7E) with no spaces, and the constructor throws `ArgumentException` for any other value. The SDK sends it as the `x-ezclassify-application-id` header on Context requests only, never on health. The id is not a credential and authorizes nothing: a request without it, or with an id the deployment has not registered, is served the same way.

An `EzClassifyClientException` carries the HTTP status, the server's `Code`, structured `Detail`, and the response's `RequestId`. Use `Kind` to handle known codes. An unfamiliar code has kind `Other` and retains its original spelling. `Detail.Field` is a JSON pointer into the request body. `Detail.Parameter` names a path or query parameter. A missing resource can be identified by `Detail.Resource.Kind` and `Detail.Resource.Id`.

For a rate limit, `RetryAfter` uses the `Retry-After` header or the number of seconds in the response body. A busy service can send the header on 503. The SDK never retries a call automatically.

Subscribe to `client.ResponseReceived` for the `X-Request-Id` of each HTTP response. Cache hits raise no event. A document containing an unpaired UTF-16 surrogate fails locally with code `INVALID_INPUT`, reason `invalid-unicode` and field `/text`. No request is sent and no HTTP status or request id is assigned.

Every call finishes within the request timeout, the `HttpClient.Timeout` of the transport (100 seconds unless you supply an `HttpClient` set otherwise), including the full response body. An `HttpClient` with an infinite timeout, a common setup when Polly owns per-try timeouts, gets the 100 seconds too, and a resilience pipeline that gives up sooner still ends the call then. A call past the deadline throws `EzClassifyClientException` with a `TimeoutException` inside; canceling your own token throws `OperationCanceledException`.

Repeated scheme reads and access-rule lists share a bounded response cache on the bound client. Identical concurrent calls share one request, and canceling one caller's token leaves the others running. Failed calls and malformed 200 responses are never cached. A 200 that lacks a member the contract requires, at any depth, throws `JsonException` whose `Path` names the member (such as `$.result.assessment`), and the next call asks the server again. A concrete Context version keeps answers until eviction; an omitted version or `latest` gives each a fixed lifetime of five minutes, two for scan, and an hour for concept descriptions, access rules and the crosswalk inventory. An answer naming a different resolved composition clears them, along with the held Context description and scheme reads, and that answer is then kept under the new composition. Anything else still in flight when the composition moves reaches its caller but is not kept. A 401 or the denial-shaped 404 `{"code":"NOT_FOUND","message":"Not found."}` clears them too. Use `ctx.ClearCache()` for fresh results or pass `new ContextCacheOptions { Enabled = false }` when you connect to stop caching results for that client. Access checks, crosswalk translation, document audits and document decisions (`Document.DecideAsync`) call the server every time, so each decision reaches the audit record. A decision is sent once and never resent by this client. After a timeout, a failure once the request left, or an answer the client cannot read, it is unknown whether the runtime recorded it; only a refusal from the runtime means nothing was written. A caller-supplied `HttpClient` must exclude the `document/decision` route from any retry or resilience policy and must not follow a 307 or 308 for it. How the .NET Framework handler treats a stale kept-alive connection is the platform's behavior and is not covered here. Cache options are fixed when the client connects. Use one client instance for one caller identity.

`await ctx.DescribeContextAsync()` returns the Context's composition: the scheme, every scheme it holds, the guides, the access policy and the crosswalks, each with its declared and resolved version. Connecting reads it and holds it, so the call costs no request, and `ClearCache()` does not drop it. The scheme reads (`SummaryAsync`, `ConceptsAsync` and the rest) are held the same way after their first request, with no lifetime, and callers that race the first read share one request. With a concrete version they are read at that version and need no description; with `latest` or no version they are read at the version the description names.

## License

Apache-2.0
