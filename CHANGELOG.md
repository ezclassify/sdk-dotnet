# Changelog

All notable changes to the EzClassify .NET SDK are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0-rc.0]

`EzClassify.Rest.Client` is the .NET client for the EzClassify REST API. It targets
.NET Standard 2.0 and .NET 8.0.

With it an application can validate a marking, combine several markings into
one, scan text with a guide, translate between schemes, and check whether a
person may read marked content.

```sh
dotnet add package EzClassify.Rest.Client --version 1.0.0-rc.0
```

To try it, start the Developer Runtime. It needs no license file and serves
built-in sample rules:

```sh
docker run --rm -p 127.0.0.1:3000:8080 ghcr.io/ezclassify/dev:1.0.0-rc.0
```

Documentation: [.NET Client](https://ezclassify.com/docs/sdk-clients/dotnet)

Things to know:

- The client contains no engine. It needs a running EzClassify Runtime.
- An access check on a marking that is not valid throws an exception instead of
  returning a decision. Withhold the content when it does.

## [1.0.0]

The first official release. An Apache-licensed HTTP client for a licensed
EzClassify REST runtime. `EzClassify.Rest.Client` is the one package: the HTTP client, the wire models
and the response parsers. It does not contain the proprietary engine or
enterprise content. It records a person's decision on a guide finding with
`Document.DecideAsync`.
