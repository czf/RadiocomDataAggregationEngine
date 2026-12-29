# Central Package Management Conversion Report

## Overview

- **Scope**: 9 SDK-style projects in `RadiocomDataAggregationEngine.sln`
- **Centralized**: 27 explicit `PackageReference` declarations covering 21 package IDs; the two projects with no direct package references remain unchanged.
- **Package version changes**: One direct change, approved by the user: align `Azure.Storage.Queues` in `Czf.Radiocom.Repository` from 12.6.0 to 12.21.0. This matches the version already resolved in the Function App and removes the advisory affecting 12.6.0.
- **SDK-provided package entries**: `Microsoft.Azure.Functions.Worker.Sdk.Analyzers` and `.Generators` appear in the package-list output but are supplied by the Functions SDK, not explicit project package references; they are not centrally managed here.
- **Package-source mapping**: Added a repository `NuGet.Config` mapping all package IDs to each of the three already-enabled sources (nuget.org, Visual Studio offline packages, and the Stack Overflow MyGet feed). This preserves current feed availability and clears `NU1507`; the wildcard mapping does not restrict package source choice.
- **Risk**: Low for the centralization mechanics. The user-approved queue alignment changes transitive package resolution in the Repository, Tests, and root host projects; those changes are enumerated below.

## Direct Package Comparison

### Changes

| Project | Package | Baseline | After CPM | Status |
| --- | --- | ---: | ---: | --- |
| `Czf.Radiocom.Repository` | `Azure.Storage.Queues` | 12.6.0 | 12.21.0 | User-approved alignment; matches the Function App's resolved version |

### Unchanged direct package versions

The remaining 26 source-declared direct references resolve exactly as before:

| Package | Version | Projects |
| --- | ---: | --- |
| `Azure.Identity` | 1.3.0 | `Czf.Radiocom.Repository` |
| `Azure.Monitor.OpenTelemetry.Exporter` | 1.10.0 | `Czf.Radiocom.Aggregation.App` |
| `Dapper` | 2.0.78 | `Czf.Radiocom.Event.Repository`, `Czf.Radiocom.Repository` |
| `Microsoft.AspNetCore.Mvc.NewtonsoftJson` | 10.0.16 | `Czf.Radiocom.Aggregation.App` |
| `Microsoft.Azure.Cosmos.Table` | 1.0.8 | `RadiocomDataAggregationEngine`, `Czf.Radiocom.Aggregation.Cache` |
| `Microsoft.Azure.Functions.Worker` | 2.52.0 | `Czf.Radiocom.Aggregation.App` |
| `Microsoft.Azure.Functions.Worker.Extensions.Http.AspNetCore` | 2.1.1 | `Czf.Radiocom.Aggregation.App` |
| `Microsoft.Azure.Functions.Worker.Extensions.Storage.Queues` | 5.5.6 | `Czf.Radiocom.Aggregation.App` |
| `Microsoft.Azure.Functions.Worker.OpenTelemetry` | 1.2.0 | `Czf.Radiocom.Aggregation.App` |
| `Microsoft.Azure.Services.AppAuthentication` | 1.6.0 | `Czf.Radiocom.Event.Repository`, `Czf.Radiocom.Shared` |
| `Microsoft.Extensions.Logging.Abstractions` | 3.1.13 | `Czf.Radiocom.Repository` |
| `Microsoft.Extensions.Options` | 3.1.13 | `Czf.Radiocom.Event.Repository`, `Czf.Radiocom.Repository`, `Czf.Radiocom.Shared` |
| `Microsoft.NET.Test.Sdk` | 16.8.3 | `Czf.Radiocom.Tests` |
| `Newtonsoft.Json` | 13.0.4 | `Czf.Radiocom.Aggregation.App` |
| `NSubstitute` | 4.2.2 | `Czf.Radiocom.Tests` |
| `NSubstitute.Analyzers.CSharp` | 1.0.14 | `Czf.Radiocom.Tests` |
| `NUnit` | 3.13.1 | `Czf.Radiocom.Tests` |
| `NUnit3TestAdapter` | 3.17.0 | `Czf.Radiocom.Tests` |
| `OpenTelemetry.Extensions.Hosting` | 1.22.0 | `Czf.Radiocom.Aggregation.App` |
| `System.Data.SqlClient` | 4.8.2 | `Czf.Radiocom.Event.Repository`, `Czf.Radiocom.Shared` |

No `VersionOverride` entries were needed.

## Transitive Dependency Comparison

The queue alignment caused resolved dependency-graph changes only in `Czf.Radiocom.Repository`, `Czf.Radiocom.Tests`, and `RadiocomDataAggregationEngine`:

- 26 transitive package version changes across those projects (including `Azure.Core`, `Azure.Storage.Common`, and `Azure.Storage.Queues`).
- 12 newly present transitive package entries: `System.ClientModel`, `System.IO.Hashing`, `System.Runtime.CompilerServices.Unsafe`, and `System.Text.Encodings.Web` in each of the three projects.
- One removed transitive package entry: `System.Buffers` 4.5.0 in `Czf.Radiocom.Tests`.

The Function App already resolved `Azure.Storage.Queues` 12.21.0 before CPM and its queue dependency versions did not change. No other projects' resolved dependency graphs changed.

## Validation

- Captured baseline and post-conversion package snapshots and MSBuild binary logs: `baseline-packages.json`, `baseline-packages-transitive.json`, `baseline-vulnerable-packages.json`, `baseline.binlog`, and their `after-cpm-*` counterparts plus `after-cpm.binlog`.
- Verified 9 projects, 27 explicit project package references, 21 central package entries, zero remaining project `PackageReference` `Version` attributes, and zero missing central versions.
- Clean solution restore and build succeeded: 0 errors and 26 warnings. The baseline build had 28 warnings; the new `NU1507` warning was eliminated by the repository source mapping. Remaining warnings are existing vulnerability advisories and Functions SDK/runtime identifier warnings, not introduced by CPM.
- Test project run: 2 passed and 2 failed. `Test1` could not connect to SQL Server; `Test2` encountered an Azure Table Storage conflict. These match the existing environment-dependent test limitations and are not caused by CPM.

## Follow-up Items

- [ ] Update vulnerable `Azure.Identity` 1.3.0 and `System.Data.SqlClient` 4.8.2 references in the solution upgrade task.
- [ ] Resolve the deprecated `Microsoft.Azure.Cosmos.Table` package in the solution upgrade task.
- [ ] Investigate the pre-existing Functions SDK warning `AZFW0108` and runtime identifier warning `NETSDK1206` during the solution upgrade.
- [ ] Run SQL Server- and Azure Table-dependent tests in an environment with those services available.
