# Czf.Radiocom.Aggregation.App.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net6.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 3
- **Dependants**: 0
- **Number of Files**: 9
- **Number of Files with Incidents**: 2
- **Lines of Code**: 478
- **Estimated LOC to modify**: 4+ (at least 0.8% of the project)

## Related Projects

**Depends on (3)** — projects this one references:

- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Aggregation.Cache\Czf.Radiocom.Aggregation.Cache.csproj](../projects/Czf.Radiocom.Aggregation.Cache.md)
- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Repository\Czf.Radiocom.Repository.csproj](../projects/Czf.Radiocom.Repository.md)
- [C:\dev\solutions\RadiocomDataAggregationEngine\RadiocomDataAggregationEngine\RadiocomDataAggregationEngine.csproj](../projects/RadiocomDataAggregationEngine.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["Czf.Radiocom.Aggregation.App.csproj"]
        MAIN["<b>📦&nbsp;Czf.Radiocom.Aggregation.App.csproj</b><br/><small>net6.0</small>"]
        click MAIN "../projects/Czf.Radiocom.Aggregation.App.md"
    end
    subgraph downstream["Dependencies (3)"]
        P2["<b>📦&nbsp;Czf.Radiocom.Aggregation.Cache.csproj</b><br/><small>net6.0</small>"]
        P3["<b>📦&nbsp;Czf.Radiocom.Repository.csproj</b><br/><small>net6.0</small>"]
        P4["<b>📦&nbsp;RadiocomDataAggregationEngine.csproj</b><br/><small>net6.0</small>"]
        click P2 "../projects/Czf.Radiocom.Aggregation.Cache.md"
        click P3 "../projects/Czf.Radiocom.Repository.md"
        click P4 "../projects/RadiocomDataAggregationEngine.md"
    end
    MAIN --> P2
    MAIN --> P3
    MAIN --> P4

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 4 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 445 |  |
| ***Total APIs Analyzed*** | ***449*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| Microsoft.Azure.WebJobs.Extensions.Storage | 4.0.4 | — | 🔴 Mandatory | NuGet package functionality is included with framework reference |
| Microsoft.Extensions.DependencyInjection | 6.0.0 | 10.0.16 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.Extensions.DependencyInjection.Abstractions | 6.0.0 | 10.0.16 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.NET.Sdk.Functions | 4.1.1 | Replace with new package Microsoft.Azure.Functions.Worker.Extensions.Http=3.3.0;Microsoft.Azure.Functions.Worker.Sdk=2.1.0;Microsoft.Azure.Functions.Worker=2.52.0 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.NET.Sdk.Functions | 4.1.1 | — | 🔵 Optional | NuGet package is deprecated |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

