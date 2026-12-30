# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v11.0.

Detailed findings live alongside this file in `assessment/`. This page is the index: read it first, then open only the documents you need.

## Table of Contents

- [Executive Summary](#executive-summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Detailed Reports](#detailed-reports)
  - [Projects Relationship Graph](assessment/project-graph.md)
  - [Aggregate NuGet packages details](assessment/nuget/aggregate-packages.md)
  - [Most Frequent API Issues (complete list)](assessment/api-issues/most-frequent-api-issues.md)
  - [Project Details](#project-details)

## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 9 | All require upgrade |
| Total NuGet Packages | 229 | 7 need upgrade |
| Total Code Files | 65 |  |
| Total Code Files with Incidents | 12 |  |
| Total Lines of Code | 2530 |  |
| Total Number of Issues | 34 |  |
| Proposed Target Framework | net11.0 |  |
| Estimated LOC to modify | 12+ | at least 0.5% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| [Czf.Radiocom.Aggregation.App\Czf.Radiocom.Aggregation.App.csproj](assessment/projects/Czf.Radiocom.Aggregation.App.md) | net10.0 | 🟡 Medium | 1 | 1 | 0 | 1+ | AzureFunctions, Sdk Style = True |
| [Czf.Radiocom.Aggregation.Cache\Czf.Radiocom.Aggregation.Cache.csproj](assessment/projects/Czf.Radiocom.Aggregation.Cache.md) | net6.0 | 🟢 Low | 1 | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [Czf.Radiocom.Aggregation.Contracts\Czf.Radiocom.Aggregation.Contracts.csproj](assessment/projects/Czf.Radiocom.Aggregation.Contracts.md) | net6.0 | 🟢 Low | 0 | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [Czf.Radiocom.Aggregation.Entities\Czf.Radiocom.Aggregation.Entities.csproj](assessment/projects/Czf.Radiocom.Aggregation.Entities.md) | net6.0 | 🟢 Low | 0 | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [Czf.Radiocom.Event.Repository\Czf.Radiocom.Event.Repository.csproj](assessment/projects/Czf.Radiocom.Event.Repository.md) | net6.0 | 🟢 Low | 2 | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [Czf.Radiocom.Repository\Czf.Radiocom.Repository.csproj](assessment/projects/Czf.Radiocom.Repository.md) | net6.0 | 🟢 Low | 5 | 8 | 0 | 8+ | ClassLibrary, Sdk Style = True |
| [Czf.Radiocom.Shared.Contracts\Czf.Radiocom.Shared.csproj](assessment/projects/Czf.Radiocom.Shared.md) | net6.0 | 🟢 Low | 2 | 3 | 0 | 3+ | ClassLibrary, Sdk Style = True |
| [Czf.Radiocom.Tests\Czf.Radiocom.Tests.csproj](assessment/projects/Czf.Radiocom.Tests.md) | net6.0 | 🟢 Low | 0 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [RadiocomDataAggregationEngine\RadiocomDataAggregationEngine.csproj](assessment/projects/RadiocomDataAggregationEngine.md) | net6.0 | 🟢 Low | 1 | 0 | 0 |  | ClassLibrary, Sdk Style = True |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 222 | 96.9% |
| ⚠️ Incompatible | 1 | 0.4% |
| 🔄 Upgrade Recommended | 6 | 2.6% |
| ***Total NuGet Packages*** | ***229*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 3 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 9 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 2464 |  |
| ***Total APIs Analyzed*** | ***2476*** |  |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| M:System.Uri.#ctor(System.String) | 4 | 33.3% | Behavioral Change |
| T:System.Uri | 4 | 33.3% | Behavioral Change |
| M:Microsoft.Extensions.Hosting.HostingAbstractionsHostExtensions.Run(Microsoft.Extensions.Hosting.IHost) | 1 | 8.3% | Behavioral Change |
| M:System.Data.SqlClient.SqlConnection.#ctor(System.String) | 1 | 8.3% | Source Incompatible |
| P:System.Data.SqlClient.SqlConnection.AccessToken | 1 | 8.3% | Source Incompatible |
| T:System.Data.SqlClient.SqlConnection | 1 | 8.3% | Source Incompatible |

The table above is the top 10. See [the complete list](assessment/api-issues/most-frequent-api-issues.md) for every affected API.

## Detailed Reports

- [Projects Relationship Graph](assessment/project-graph.md)
- [Aggregate NuGet packages details](assessment/nuget/aggregate-packages.md)
- [Most Frequent API Issues (complete list)](assessment/api-issues/most-frequent-api-issues.md)

### Project Details

- [Czf.Radiocom.Aggregation.App\Czf.Radiocom.Aggregation.App.csproj](assessment/projects/Czf.Radiocom.Aggregation.App.md)
- [Czf.Radiocom.Aggregation.Cache\Czf.Radiocom.Aggregation.Cache.csproj](assessment/projects/Czf.Radiocom.Aggregation.Cache.md)
- [Czf.Radiocom.Aggregation.Contracts\Czf.Radiocom.Aggregation.Contracts.csproj](assessment/projects/Czf.Radiocom.Aggregation.Contracts.md)
- [Czf.Radiocom.Aggregation.Entities\Czf.Radiocom.Aggregation.Entities.csproj](assessment/projects/Czf.Radiocom.Aggregation.Entities.md)
- [Czf.Radiocom.Event.Repository\Czf.Radiocom.Event.Repository.csproj](assessment/projects/Czf.Radiocom.Event.Repository.md)
- [Czf.Radiocom.Repository\Czf.Radiocom.Repository.csproj](assessment/projects/Czf.Radiocom.Repository.md)
- [Czf.Radiocom.Shared.Contracts\Czf.Radiocom.Shared.csproj](assessment/projects/Czf.Radiocom.Shared.md)
- [Czf.Radiocom.Tests\Czf.Radiocom.Tests.csproj](assessment/projects/Czf.Radiocom.Tests.md)
- [RadiocomDataAggregationEngine\RadiocomDataAggregationEngine.csproj](assessment/projects/RadiocomDataAggregationEngine.md)


