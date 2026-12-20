# <img src="assets/icon.svg" alt="" width="32"> EzClassify .NET SDK

[![CI](https://github.com/ezclassify/sdk-dotnet/actions/workflows/ci.yml/badge.svg)](https://github.com/ezclassify/sdk-dotnet/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/EzClassify.Rest.Client?label=EzClassify.Rest.Client)](https://www.nuget.org/packages/EzClassify.Rest.Client)
[![license: Apache-2.0](https://img.shields.io/badge/license-Apache--2.0-blue.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-netstandard2.0%20%7C%20net8.0-512BD4.svg)](EzClassify.sln)

.NET client library for the EzClassify REST API, installed as a NuGet package. It is a classification marking parser, validator and rollup with need-to-know access checks: it validates security markings and sensitivity labels, rolls up input markings, and checks who may access a marked document. It works with IC Classification and Control Markings (CAPCO), Controlled Unclassified Information (CUI), Traffic Light Protocol (TLP) 2.0, Common Vulnerability Scoring System (CVSS), or marking rules you write yourself. It needs a running EzClassify runtime. The free developer runtime includes TLP 2.0, CVSS and demo subsets of CAPCO and CUI; the full CAPCO and CUI schemes are licensed content.

It contains no engine or scheme content and runs in any .NET application.

The [ezclassify/contracts](https://github.com/ezclassify/contracts) repository owns
document and wire types; EzClassify Runtime owns
marking and access evaluation. This client owns HTTP transport, response decoding, caching, and
language-native conveniences. Evaluation operations address a published Context;
health and Context discovery use the deployment endpoint.

## Install

```sh
dotnet add package EzClassify.Rest.Client
```

The package targets `netstandard2.0` and also ships a `net8.0` build. CI builds and tests on .NET 10; the `netstandard2.0` output is what a .NET Framework 4.7.2+ host would load, but no job exercises it there.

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

### Swap to your runtime

Four values change: the base URL, the Context, your application id and the caller token. The calls stay the same. Your runtime administrator issues the credentials: `EZC_ACCESS_TOKEN` (caller identity) and `EZC_CONTEXT_TOKEN` (signed Context credential). Use the Context id your runtime publishes, and omit the version to let the server choose: the token's default, or the newest published.

```csharp
using EzClassify;

// Supplied by the runtime administrator; keep tokens out of source control.
var credentials = new RestClientCredentials(
    Environment.GetEnvironmentVariable("EZC_ACCESS_TOKEN")
        ?? throw new InvalidOperationException("Set EZC_ACCESS_TOKEN."),
    Environment.GetEnvironmentVariable("EZC_CONTEXT_TOKEN")
        ?? throw new InvalidOperationException("Set EZC_CONTEXT_TOKEN."),
    applicationId: "your-application-id");
var baseUrl = Environment.GetEnvironmentVariable("EZC_API_URL")
    ?? throw new InvalidOperationException("Set EZC_API_URL.");

// Root client: health and Context discovery.
using var root = new EzClassifyClient(baseUrl, credentials);
Console.WriteLine($"server: {(await root.PingAsync()).EngineVersion}");
var contexts = await root.ListContextsAsync();

// Bound client: the Context composes scheme, guides, access, and crosswalks.
using var ctx = await EzClassifyClient.ConnectAsync(
    baseUrl, "your-context-id", version: null, credentials);
var result = (await ctx.Scheme!.ProcessAsync("your marking")).Result;
Console.WriteLine($"{result.Rendered} {result.Valid}");
Console.WriteLine($"resolved: {ctx.ResolvedVersion}");
```

The `applicationId` above names your application in the runtime's usage counts; it is the id the application is registered under, passed as the third argument:

```csharp
var credentials = new RestClientCredentials(accessToken, contextToken, applicationId: "case-intake-portal");
```

An id is 1 to 128 printable ASCII characters (0x21 to 0x7E) with no spaces, and the constructor throws `ArgumentException` for any other value. The SDK sends it as the `x-ezclassify-application-id` header on Context requests only, never on health. The id is not a credential and authorizes nothing: a request without it, or with an id the deployment has not registered, is served the same way. Keep one client and its caches per caller; your application owns user sign-in and token refresh.

Pass a concrete version to pin one, or omit the version to let the server choose: the token's default, or the newest published. With the version omitted, operation paths carry no version segment, so the token's default applies; `latest` asks for the newest published by name. The concrete immutable version the server resolved is on `ResolvedVersion`. The bound groups are `Scheme`, `Guide`, `Access`, `Crosswalk`, and `Document`; they are null on the root discovery client, hence the `!`.

The bound client caches repeated scheme `Process`, `Validate`, `Explain`, `Suggest`, `SuggestForCategories`, `Aggregate`, `AggregateAssertions`, `Scan`, `Render`, `DescribeConcept`, `Diff`, `ApplyPreset` and `ViewAsync` results, plus `Guide.ViewAsync`, `Access.Rules` and `Crosswalk.DescribeAsync`. The scheme reads (`SummaryAsync`, `ConceptsAsync`, `CategoriesAsync`, `FormatsAsync`, `ScopesAsync` and `LabelPresetsAsync`) reach the server once each and are then held with the connection. They are always read at a concrete version: the one you connected with, or with `latest` or no version, the one the Context description names. Callers that race the first read of the description or of one scheme read share one request. Everything else reaches the server on every call: guide scan and evaluation, `CheckCoverage`, `Notices`, `DescribeRequirements`, crosswalk translation, and document audit, decision and assessment.

Every field of a request is part of its cache key, so two `ProcessAsync` calls that name different `outputs` or `suggestFor` are two entries. The operation is part of the key too: `ExplainAsync` and `ProcessAsync` never share an entry, and access decisions always reach the server. Identical concurrent calls share one request. Canceling one caller's `CancellationToken` settles only that caller; the request itself is canceled when its last caller has gone, and a cancellation after the answer arrived evicts nothing. A failed call is not cached, and neither is a 200 that is missing a member the contract requires: the next call retries. Results are read-only, so changing the collections in one caller's result cannot change what another caller, or a later cached read, receives.

Each client holds up to 500 results. A concrete Context version keeps results until eviction. An omitted version or `latest` bounds their lifetime instead: five minutes generally, two minutes for scan, and one hour for concept descriptions, access rules and the crosswalk inventory. These lifetimes are fixed. Every answer names the composition that produced it in `X-EzClassify-Resolved-Composition`, error answers included, and when one names a different composition than the client has seen, the client drops its cached results, the held description and the held scheme reads, whether the version is pinned or not. That holds for any composition other than the last one seen, an earlier one included. The answer that noticed the move is kept under the new composition; anything else in flight across the move reaches its caller and is not kept. A 401, or the 404 with exactly `{"code":"NOT_FOUND","message":"Not found."}` that a deployment running authentication sends an unauthenticated caller, clears the cached results. A 404 that names a missing resource, such as `guide_not_found`, leaves them alone and is not cached. Call `ctx.ClearCache()` for fresh results; the description and the scheme reads stay. Pass `new ContextCacheOptions { Enabled = false }` when you connect to stop caching results for that client.

`await ctx.DescribeContextAsync()` returns what the Context is made of: the composed scheme, every scheme it holds with its selector and roles, the guides, the access policy, and the crosswalks, each with the version the Context declares and the concrete version that answered. Record these when you need to say which artifacts a decision was made against. Connecting reads the description and nothing else, and the client holds it, so this call costs no request and `ClearCache()` does not drop it. It is read again only after the composition moves.

Access and document decisions reach the server every time, so each decision has its audit record. Document audit, document decisions and assessment, access requirements, and crosswalk translation are never cached, and neither are the access checks.

Cache options are fixed when the client connects. Scope each client to one caller identity, including when an HTTP handler supplies credentials from request context.

## API surface

| Operation | API |
|---|---|
| health / Context discovery | root `PingAsync`, `ListContextsAsync`, `ListContextVersionsAsync` |
| validate / process / explain / suggest / aggregate / scan | `Scheme.*` |
| render / diff / coverage / concept describe | `Scheme.*` |
| scheme reads: summary, concepts, categories, formats, scopes, label presets | `Scheme.SummaryAsync`, `ConceptsAsync`, `CategoriesAsync`, `FormatsAsync`, `ScopesAsync`, `LabelPresetsAsync` |
| the same operations and reads on another scheme the Context holds | `Schemes.Get(key).*` |
| access checks / requirements / rule list, and the policy's own marking | `Access.*`, `Access.MarkingAsync` |
| guide scan / evaluate / view | `Guide.*` |
| crosswalk translation, and the crosswalks the Context holds | `Crosswalk.TranslateAsync`, `Crosswalk.DescribeAsync` |
| Context composition and component versions | `DescribeContextAsync` |
| document audit, guide decisions and access assessment | `Document.*` |

Results that describe a marking carry everything cheap to compute alongside it. `ValidateResult`, `ProcessResult` and `AggregateResult` each expose a `Notices` list, always present and empty when the marking carries none, so reading the notices for a marking does not take a second round trip. `Scheme.NoticesAsync` remains for the case where you hold assertions without a result.

Use `inputFormat` to specify how the scheme reads text. Omit it for automatic recognition. The result reports the detected format in `Recognition.InputFormat`. Use `outputFormat` to request one format or `surface/view` address. Omit it for the default output for the marking's role.

The `role` is `ProcessingRole.Whole` or `ProcessingRole.Part`. A `scope` narrows evaluation to one scheme scope. Omitting `scope` judges the complete marking and lets suggestions cover all scopes. A field that edits only the default scope should pass `summary.DefaultScope`.

`SummaryAsync()` reports `DefaultOutputFormat`, `DefaultPartOutputFormat`, `DefaultWholeOutputFormat` and the available `RoleFormats`. `FormatsAsync()` gives the roles for each format under `DefaultFor`.

`ProcessAsync` and `ExplainAsync` accept marking text, assertions or both. `ValidateAsync` and `SuggestAsync` take one source per call. For a part, set `document.Whole` to a `MarkingInput` that carries its text, assertions or both. For a whole, set `document.Parts` to the part markings. An empty list still applies document requirements. Omit the list to judge the marking on its own.

```csharp
var part = await ctx.Scheme!.ValidateAsync("(INTERNAL)",
    role: ProcessingRole.Part,
    document: new MarkingDocument { Whole = new MarkingInput { Marking = "INTERNAL" } });

var marking = await ctx.Scheme.ProcessAsync("INTERNAL",
    document: new MarkingDocument { Parts = Array.Empty<string>() });
```

`CheckCoverageAsync(whole, parts)` compares one whole with its parts. `AggregateAsync` combines text markings and `AggregateAssertionsAsync` combines sets of assertions. The default role is whole. For access checks, `environmentJson` carries additional attributes as a JSON object.

`Guide.EvaluateAsync` takes one `GuideSelection` per guide, each with its guide id and a list of selected rule ids. The result's `Targets` give each scheme's rendered marking and the effective markings it combines.

The scheme reads answer with the view types a local engine's scheme view carries: `ConceptsAsync` returns `ConceptView`, `CategoriesAsync` returns `CategoryView`, `FormatsAsync` returns `FormatView`, `LabelPresetsAsync` returns `LabelPresetView`, and `ScopesAsync` returns `SchemeScope` entries in declaration order, empty when the scheme declares none. They read the scheme of the view they are called on.

The service rejects undeclared request members and query parameters with `INVALID_INPUT`.

An `EzClassifyClientException` carries the HTTP status, the server's `Code`, structured `Detail`, and the response's `RequestId`. Use `Kind` to handle known codes. An unfamiliar code has kind `Other` and retains its original spelling. `Detail.Field` is a JSON pointer into the request body. `Detail.Parameter` names a path or query parameter. A missing resource can be identified by `Detail.Resource.Kind` and `Detail.Resource.Id`.

For a rate limit, `RetryAfter` uses the `Retry-After` header or the number of seconds in the response body. A busy service can send the header on 503. The SDK never retries a call automatically.

Subscribe to `client.ResponseReceived` for the `X-Request-Id` of each HTTP response. Cache hits raise no event. A document containing an unpaired UTF-16 surrogate fails locally with code `INVALID_INPUT`, reason `invalid-unicode` and field `/text`. No request is sent and no HTTP status or request id is assigned.

```csharp
try
{
    var result = (await ctx.Scheme!.ProcessAsync("INTERNAL")).Result;
}
catch (EzClassifyClientException error) when (error.StatusCode == 429)
{
    await Task.Delay(error.RetryAfter ?? TimeSpan.FromSeconds(1));
    // retry within your own limit
}
```

When you pass a base URL, the client creates and owns its `HttpClient`. On `net8.0` that client recycles pooled connections every two minutes so a long-lived process picks up a DNS change when the rest-api address moves. The client it creates never follows a redirect: a 307 or 308 answer throws `EzClassifyClientException` with that `StatusCode`, so a guide decision is not sent twice. Pass your own `HttpClient`, or one from `IHttpClientFactory`, and that setting and its redirect policy are yours; turn off automatic redirects on its handler.

Every call finishes within the request timeout, which is the `HttpClient.Timeout` of the transport: 100 seconds on the client it creates for a base URL, and whatever your own `HttpClient` is set to when you hand it over. The client reads it once, at construction. If your `HttpClient` has no timeout (`Timeout.InfiniteTimeSpan`), as in a common `IHttpClientFactory` setup where Polly or another resilience handler owns the per-try timeouts, the whole request still gets the same 100 seconds. The deadline covers the whole request: sending it, waiting for the response, and reading the full body, so a server that sends its headers and then stalls fails on time, and so does a handler that ignores cancellation. A call that runs past it throws `EzClassifyClientException` with a `TimeoutException` as its `InnerException`. Your own `CancellationToken` still wins when it fires first, and that surfaces as `OperationCanceledException`. A handler that gives up sooner wins the same way. When a resilience pipeline stops trying before the deadline, the call ends then, with the handler's own exception (Polly's `TimeoutRejectedException`, for example) or, if the handler lets its cancellation through, an `EzClassifyClientException` that says the transport canceled the request.

### Marking in another scheme the Context holds

A Context with crosswalks holds more than one scheme. `Scheme` works in the primary one. `Schemes.Get(key)` returns the same operations and reads bound to another, by the key `DescribeContextAsync` lists for it as its selector:

```csharp
var description = await ctx.DescribeContextAsync();
var other = description.Schemes[1].Selector;

var result = await ctx.Schemes!.Get(other).ProcessAsync(markingText);
```

Every call on the view sends the key as `?scheme=`, including the label presets and `ApplyPresetAsync`, so a marking is read and written in that scheme. Its cached results are kept apart from every other scheme's, and the same key returns the same view. A key the Context does not hold is not replaced with the primary: each call fails with the server's 404, code `NOT_FOUND`.

## Guide findings and decisions

`Document.AuditAsync` takes the document's date and the person applying guidance. `documentDate` is `YYYY-MM-DD`, and it is what a guide's duration in years counts from; without it such a duration is not resolved and the audit says so in its limitations. `actor` is the person as your application identified them from its own sign-in, never something typed into the document. The runtime judges both: a date that is not a real calendar date, an actor whose `id` or `name` is blank or holds a control character or line break, and a `reason` holding a control character other than a line break or tab are refused with code `INVALID_INPUT` and the detail `invalid-document-date`, `invalid-actor` or `invalid-reason`.

When the guides in a Context match a paragraph, each match is a `GuideNomination` in `GuideAssessment.Evaluation.Nominations`, with the rule's name, reference, text and duration, the `Passage` it was found in, and `ProposedRendered`. `GuideAssessment.Guides` lists each guide the audit searched. Show the author the guide's name, the rule's reference and the passage, and let them answer.

The guide audits; it writes nothing. Each nomination carries the `UnitId` of the unit the finding is about (the part or unmarked span holding all of its evidence, else `document`) and `Covered`, whether that unit's authored marking already meets what the rule calls for. A covered finding is not a question: list it as covered, and accepting it cites the rule. `GuideAssessment.DeterminedRequiredWhole` and each unit's `Determined` report what the accepted guidance calls for, and `UnitCoverage` and `DeterminedWholeCoverage` compare the authored markings against it. The author changes a marking in your application, and the next audit reports it as covered.

`Document.DecideAsync` records one person's answer and returns the audit of the document that answer leads to:

```csharp
var actor = new GuideActor("jrivera@agency.example", "J. Rivera, Program Analyst");
var determination = new GuideFindingDetermination(nomination.FindingId, GuideFindingDecision.Accepted)
{
    Reason = "The paragraph states what the rule describes.",
};

var recorded = await ctx.Document!.DecideAsync(documentText, determination, actor, documentDate: "2026-12-05");

Console.WriteLine(recorded.Result.Recorded); // true only when the runtime's audit log kept the record
Console.WriteLine(recorded.Result.Record.Result?.Rendered);
foreach (var surface in recorded.Result.Record.Result?.Surfaces ?? Array.Empty<RenderedSurface>())
    Console.WriteLine($"{surface.Label}: {surface.Rendered}");
```

`Reason` is optional.

A decision is sent once. Once the request has left, any exception from `DecideAsync` other than the runtime's own refusal (a dropped connection, a timeout or an answer the client cannot read) leaves it unknown whether the runtime wrote the record; only a refusal from the runtime, an `EzClassifyClientException` with a 4xx `StatusCode`, means nothing was written. `DecideAsync` never sends the request again after a failure, so call it again only when you want a second record. If you pass your own `HttpClient`, its handler must not resend the decision: exclude the `document/decision` route from any retry or resilience policy, and keep the handler from following a 307 or 308 redirect for it. The platform's own handler is outside this client's control: `SocketsHttpHandler` on .NET 10 did not resend a decision on a kept-alive connection the server closed after reading it, and what the .NET Framework handler (`HttpWebRequest`, used by the `netstandard2.0` build there) does for a stale kept-alive connection is the platform's behavior and is not covered here.

A decision on a finding the document does not hold is refused with the detail `unknown-finding`, while an audit ignores a determination it cannot match. `Recorded` is false when the runtime keeps no audit log, and the record is then what it would have kept.

## Reading a marking and writing one

Two operations answer about one marking, and they are split by who is asking. The first two examples below run against the developer runtime from the [quick start](#quick-start), and their output is what it answers. The third shows a composer's request.

`ValidateAsync` is the reader's call. Code that displays a marking, gates on it, stores it, or hands its facts to an access check calls it, with the text or with the facts a document states:

```csharp
using var ctx = await EzClassifyClient.ConnectAsync("http://localhost:3000", "cedar-valley", "1.0.0");

var read = (await ctx.Scheme!.ValidateAsync("INTERNAL")).Result;
Console.WriteLine($"{read.Rendered} valid={read.Valid} asWritten={read.InputWasValid}");
foreach (var change in read.AppliedFixes)
    Console.WriteLine($"  {change.Message}");
```

```
INTERNAL valid=True asWritten=True
  Rule "nonpublic-is-internal-by-default": added "CEDAR_VALLEY_DISTRICT" to category "allow_sharing_with"
```

`Valid` says the marking stands once the engine has settled it; `InputWasValid` says it was right as written; `AppliedFixes` lists every change settling made, here the sharing default the policy adds. The client reports both exactly as the server judged them. `ValidateAsync` also takes an `IEnumerable<Assertion>` for a marking given as facts. Pass facts only as a document or an author stated them: the `Assertions` of an earlier result are already settled, and validating those can call a marking valid whose text was not.

`ProcessAsync` is the author's call. It answers everything `ValidateAsync` does, settled the same way, plus what someone writing the marking needs: the corrections to the text in `Recognition.Corrections`, the fix paths the server has proven, a rendering for each output you name, and picker options for the categories you name.

```csharp
var draft = (await ctx.Scheme.ProcessAsync("INTERNAL//FINANCIAL INFORMATION")).Result;
Console.WriteLine($"{draft.Rendered} valid={draft.Valid}");
foreach (var error in draft.Errors)
    Console.WriteLine($"  {error.Message}");
foreach (var fix in draft.ProposedFixes)
    Console.WriteLine($"  fix: {fix.Rendered}");
```

```
INTERNAL//FINANCIAL INFORMATION valid=False
  Financial information is confidential at minimum.
  fix: CONFIDENTIAL//FINANCIAL INFORMATION
  fix: INTERNAL
```

A composer sends what was typed together with the facts already picked, names the outputs it previews, and asks for the options of the pickers it shows, all in one request:

```csharp
var typed = "FINANCIAL INFORMATION";
var pickedSoFar = new[]
{
    new Assertion("level", "CONFIDENTIAL", AssertionConfidence.Certain, "user"),
};

var keystroke = (await ctx.Scheme.ProcessAsync(
    typed,
    assertions: pickedSoFar,
    outputs: new[] { "long" },
    suggestFor: new[] { "level" })).Result;

var preview = keystroke.Renders["long"].Rendered;
var options = keystroke.SuggestionsFor!["level"].Suggestions;
```

`Renders` holds only the outputs you name, and `SuggestionsFor` is null unless you name categories. Outputs are spelled the way the scheme declares them: a format id here, a `surface/view` address for a scheme that declares surfaces. `SuggestForCategoriesAsync` answers the same map on its own, for a picker that needs options without processing the marking.

Inputs and results are sealed records. The members a record requires go through its constructor, as `Assertion` is built above, and a reference-typed one refuses null. The optional members are settable properties that start null; set them in an object initializer. A member a later release adds is optional, so code that builds these records keeps compiling. Building and reading them works from C# 7.3, the default for a .NET Framework project.

Each validation error has an `Id` unique within its report, a `Kind` and a `Message`. `RuleId` identifies an authored rule or requirement. `DidYouMean` offers category-qualified alternatives. A proven fix lists the error ids it clears in `Resolves`. Other errors can still remain.

Scan spans count UTF-8 bytes in the exact input text, with an exclusive end. Use `Utf8Offsets.Slice(text, span)` for one span or `new Utf8OffsetMap(text)` for many. A scan match carries `Validation`. On an unread mark, `Errors == null` means the mark was discovered but not evaluated. An empty list means it was evaluated and no errors were reported.

`ExplainAsync` takes what `ProcessAsync` takes, apart from `outputs`, `suggestFor` and `evaluateConditions`, and returns the trace instead: what was read, repaired, inferred and found wrong, and what was written. It is for the moment someone asks why.

`SuggestAsync` takes either text or an `IEnumerable<Assertion>`, as separate overloads. An empty string and an empty sequence are valid supplied inputs; null is refused before transport. Only the text overload accepts `inputFormat`. The facts overload sends `assertions` without sending `marking` or `inputFormat`. Both forward `outputFormat`, `filter`, `scope`, and `includeGated` unchanged.

`Assertion.Source` preserves labels such as `stated`, `infer`, `whole` and labels supplied by the host. `SourceRule` identifies an authored rule. `SourceCode` identifies an engine cause.

A resource refusal retains cached answers. A 401 or a concealed 404 clears them.

## Versioning

SDK `major.minor` tracks the rest-api `major.minor`; patch versions may drift. `client.EngineSpecVersion` is the spec version this SDK was built against, `await client.PingAsync()` returns the live server version, and the first mismatch writes a one-time notice to `System.Diagnostics.Trace`, which any trace listener can route into your own logging. The shared conformance corpus checks request serialization and response decoding across clients. Acceptance against a live deployment is a separate lane.

## Demo

[`examples/server-tour`](examples/server-tour/README.md) walks the main client calls and runs against the developer runtime from the [quick start](#quick-start) once `EZC_API_URL` is set to `http://localhost:3000`. It requires the .NET 10 SDK. Its README shows the expected output and how to point it at your runtime.

## Integration testing

The [quick start](#quick-start) runtime also evaluates what your application needs to test connectivity, response handling, and access-decision logging.

A denied access decision is a successful response with `granted: false`; handle transport or authentication failures separately. The access example below logs the outcome and rule explanations without copying subject attributes or credentials. In your backend, derive attributes from trusted identity data and add your application's correlation ID and resource reference. Apply your log retention and redaction policy to returned explanations too.

```csharp
using EzClassify;

try
{
    using var ctx = await EzClassifyClient.ConnectAsync(
        "http://localhost:3000", "cedar-valley", "1.0.0");
    var decision = (await ctx.Access!.CheckAsync("CONFIDENTIAL", "{}")).Result;
    Console.WriteLine($"granted={decision.Granted}");
    foreach (var rule in decision.Rules)
        Console.WriteLine($"{rule.Rule.RuleId} {rule.Outcome} {rule.Reason}");
}
catch (EzClassifyClientException error)
{
    Console.Error.WriteLine($"Integration request failed: {error.StatusCode} {error.Message}");
}
```

To rehearse transport failures such as a 429, a dropped connection or a malformed body, run the Apache-2.0 [conformance server](https://github.com/ezclassify/contracts/tree/main/packages/conformance-server#testing-an-application-integration) (Node.js 22 or 24). It replays recorded failures on demand, which the developer runtime does not produce. Clear the client response cache or create a new client between runs so an earlier answer does not hide the scenario.

## Reporting issues

Issues are tracked centrally for the whole EzClassify family. File bugs and feature requests, or ask a question, at [github.com/ezclassify/ezclassify](https://github.com/ezclassify/ezclassify) (Issues and Discussions). For vulnerabilities, follow the [security policy](https://github.com/ezclassify/ezclassify/blob/main/SECURITY.md) instead.

## Links

The [API reference overview](docs/index.md) describes the two shipped libraries
and generated wire models. Their XML documentation also supports IntelliSense.

Website and runtime access: [ezclassify.com](https://ezclassify.com) · Contributing: [CONTRIBUTING.md](CONTRIBUTING.md) · Security: [policy](https://github.com/ezclassify/ezclassify/blob/main/SECURITY.md) · Engineering standards: [STANDARDS.md](./STANDARDS.md)

## License

[Apache License 2.0](LICENSE) © EzClassify, LLC
