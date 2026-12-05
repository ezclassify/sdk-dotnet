# Changelog

All notable changes to the EzClassify .NET SDK are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0-rc.0]

First release candidate of `EzClassify.Rest.Client`. The package provides the
.NET HTTP client, wire models, and response parsers for the EzClassify REST API.

## [1.0.0]

The first public release. An Apache-licensed HTTP client for a licensed
EzClassify REST runtime. `EzClassify.Rest.Client` is the one package: the HTTP client, the wire models
and the response parsers. It does not contain the proprietary engine or
enterprise content. It records a person's decision on a guide finding with
`Document.DecideAsync`.
