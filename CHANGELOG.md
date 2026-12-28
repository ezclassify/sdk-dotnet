# Changelog

All notable changes to the EzClassify .NET SDK are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0-rc.1]

Release candidate of `EzClassify.Rest.Client`, the .NET HTTP client and models for
the EzClassify REST API.

- `Assertion.Refused` is true on every assertion in the result for a marking that
  was not valid or was not read completely. The client sends the mark back when you
  pass the assertion on. An access check given one throws an exception instead of
  returning a decision.
- `AggregateExplanation.LeftOut` lists the concepts that were left out of a
  combined marking.
- `FormatView.Phrases` lists the values a format writes together under a name or
  written form of their own, as `FormatPhrase` records.

All three are optional properties. Existing constructors are unchanged.

## [1.0.0-rc.0]

First release candidate of `EzClassify.Rest.Client`. The package provides the
.NET HTTP client, wire models, and response parsers for the EzClassify REST API.

## [1.0.0]

The first public release. An Apache-licensed HTTP client for a licensed
EzClassify REST runtime. `EzClassify.Rest.Client` is the one package: the HTTP client, the wire models
and the response parsers. It does not contain the proprietary engine or
enterprise content. It records a person's decision on a guide finding with
`Document.DecideAsync`.
