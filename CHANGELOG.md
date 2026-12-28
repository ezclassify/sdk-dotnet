# Changelog

All notable changes to the EzClassify .NET SDK are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0-rc.0]

`EzClassify.Rest.Client` is the .NET client for the EzClassify REST API. The package
provides the HTTP client, wire models and response parsers. It contains no engine:
the server makes every marking and access decision.

- Pass assertions on unchanged. `Assertion.Refused` is true on every assertion in
  the result for a marking that was not valid or was not read completely. An access
  check given one throws an exception instead of returning a decision.
- `AggregateExplanation.LeftOut` lists the concepts that were left out of a
  combined marking.
- `FormatView.Phrases` lists, as `FormatPhrase` records, the values a format writes
  together under a name or written form of their own.

All three properties are `null` when the server sends no value.

## [1.0.0]

The first official release. An Apache-licensed HTTP client for a licensed
EzClassify REST runtime. `EzClassify.Rest.Client` is the one package: the HTTP client, the wire models
and the response parsers. It does not contain the proprietary engine or
enterprise content. It records a person's decision on a guide finding with
`Document.DecideAsync`.
