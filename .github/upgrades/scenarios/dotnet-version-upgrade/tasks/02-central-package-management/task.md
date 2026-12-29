# 02-central-package-management: Centralize NuGet package versions

Add Central Package Management for all nine SDK-style projects before changing target frameworks. Move source-declared direct package versions into the solution-level `Directory.Packages.props`; preserve their current versions except for the user-approved `Azure.Storage.Queues` alignment in `Czf.Radiocom.Repository` from 12.6.0 to 12.21.0.

**Done when**: Direct package references use the central version declarations, the only package version change is the user-approved queue-package alignment, and the solution restores and builds with its current target frameworks.

## Scope Inventory

- **Projects affected**: all nine SDK-style projects in `RadiocomDataAggregationEngine.sln`; all target frameworks stay unchanged in this task (eight projects are `net6.0`; `Czf.Radiocom.Aggregation.App` is `net10.0`).
- **Distinct concern**: centralize the source-declared direct `PackageReference` versions. There are 27 explicit references across seven projects, covering 21 unique package IDs. `Czf.Radiocom.Aggregation.Contracts` and `Czf.Radiocom.Aggregation.Entities` have no direct package references.
- **Existing package-management state**: no `Directory.Packages.props` or `Directory.Build.props`/`.targets` exists in the repository. `get_project_dependencies` and source scans found no local imported package references, property-based/conditional package versions, or existing `VersionOverride` entries.
- **SDK-managed references**: `dotnet package list` reports two additional top-level Function Worker analyzer/generator packages (`Microsoft.Azure.Functions.Worker.Sdk.Analyzers` 1.2.2 and `Microsoft.Azure.Functions.Worker.Sdk.Generators` 1.4.0). They are supplied by the Azure Functions SDK, are not explicit project `PackageReference` declarations, and will not be added to CPM.

## Direct Package Inventory

| Project | Source-declared packages and baseline versions |
| --- | --- |
| `RadiocomDataAggregationEngine` | `Microsoft.Azure.Cosmos.Table` 1.0.8 |
| `Czf.Radiocom.Event.Repository` | `Dapper` 2.0.78; `Microsoft.Azure.Services.AppAuthentication` 1.6.0; `Microsoft.Extensions.Options` 3.1.13; `System.Data.SqlClient` 4.8.2 |
| `Czf.Radiocom.Aggregation.Contracts` | None |
| `Czf.Radiocom.Aggregation.Entities` | None |
| `Czf.Radiocom.Tests` | `Microsoft.NET.Test.Sdk` 16.8.3; `NSubstitute` 4.2.2; `NSubstitute.Analyzers.CSharp` 1.0.14; `NUnit` 3.13.1; `NUnit3TestAdapter` 3.17.0 |
| `Czf.Radiocom.Aggregation.Cache` | `Microsoft.Azure.Cosmos.Table` 1.0.8 |
| `Czf.Radiocom.Aggregation.App` | `Microsoft.Azure.Functions.Worker` 2.52.0; `Microsoft.Azure.Functions.Worker.Extensions.Http.AspNetCore` 2.1.1; `Microsoft.Azure.Functions.Worker.Extensions.Storage.Queues` 5.5.6; `Microsoft.Azure.Functions.Worker.OpenTelemetry` 1.2.0; `OpenTelemetry.Extensions.Hosting` 1.22.0; `Azure.Monitor.OpenTelemetry.Exporter` 1.10.0; `Microsoft.AspNetCore.Mvc.NewtonsoftJson` 10.0.16; `Newtonsoft.Json` 13.0.4 |
| `Czf.Radiocom.Repository` | `Azure.Identity` 1.3.0; `Azure.Storage.Queues` 12.6.0 baseline (user-approved central version 12.21.0); `Dapper` 2.0.78; `Microsoft.Extensions.Logging.Abstractions` 3.1.13; `Microsoft.Extensions.Options` 3.1.13 |
| `Czf.Radiocom.Shared` | `Microsoft.Azure.Services.AppAuthentication` 1.6.0; `Microsoft.Extensions.Options` 3.1.13; `System.Data.SqlClient` 4.8.2 |

## Baseline and Resolution Findings

- The clean solution build succeeded before conversion and emitted 28 existing warnings (package vulnerability advisories, Functions SDK restore warning AZFW0108, and runtime identifier warning NETSDK1206); `baseline.binlog` was captured.
- Valid JSON package snapshots were captured for direct packages (`baseline-packages.json`), transitive dependencies (`baseline-packages-transitive.json`), and direct-package advisories (`baseline-vulnerable-packages.json`).
- The direct-reference audit found no existing version conflicts. `Azure.Storage.Queues` is 12.6.0 as a source-declared direct reference in `Czf.Radiocom.Repository` but resolves to 12.21.0 transitively in the Function App. User selected aligning the Repository direct reference to 12.21.0; this is the only intentional package version change in this task and does not exceed the version already present in the solution.
- The baseline vulnerability scan reports `Azure.Identity` 1.3.0 (moderate/high advisories), `System.Data.SqlClient` 4.8.2 (moderate/high advisories), and `Azure.Storage.Queues` 12.6.0 (moderate advisory). After the approved queue alignment, the post-conversion advisory scan no longer reports `Azure.Storage.Queues`; `Azure.Identity` and `System.Data.SqlClient` advisories remain for task 03.
- The user-level NuGet configuration enables nuget.org, the Visual Studio offline feed, and the Stack Overflow MyGet feed, and NU1507 appears when CPM is enabled. To preserve existing feed availability without altering user-level configuration, add a repository `NuGet.Config` source-mapping entry mapping all package IDs to each of those already-enabled sources. This removes NU1507 but deliberately does not restrict feed choice.
- Validation after CPM and source mapping: clean solution restore and build succeeded with 0 errors and 26 warnings; NU1507 is absent (baseline build had 28 warnings). All 27 explicit project package references now use CPM; the only direct resolved version change is the user-approved queue alignment. Transitive dependency changes are limited to the queue-package graph in `Czf.Radiocom.Repository`, `Czf.Radiocom.Tests`, and `RadiocomDataAggregationEngine`, the projects that previously resolved 12.6.0.
- Existing test project run: 2 passed; 2 failed because the environment's SQL Server is unavailable and the shared Azure Table test encountered a conflict, consistent with the prior baseline test limitations.
