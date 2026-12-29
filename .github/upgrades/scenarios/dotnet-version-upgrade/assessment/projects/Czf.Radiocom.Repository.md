# Czf.Radiocom.Repository\Czf.Radiocom.Repository.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net6.0
- **Proposed Target Framework:** net11.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 2
- **Dependants**: 2
- **Number of Files**: 13
- **Number of Files with Incidents**: 2
- **Lines of Code**: 546
- **Estimated LOC to modify**: 8+ (at least 1.5% of the project)

## Related Projects

**Depends on (2)** — projects this one references:

- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Aggregation.Contracts\Czf.Radiocom.Aggregation.Contracts.csproj](../projects/Czf.Radiocom.Aggregation.Contracts.md)
- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Shared.Contracts\Czf.Radiocom.Shared.csproj](../projects/Czf.Radiocom.Shared.md)

**Depended on by (2)** — projects that reference this one:

- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Aggregation.App\Czf.Radiocom.Aggregation.App.csproj](../projects/Czf.Radiocom.Aggregation.App.md)
- [C:\dev\solutions\RadiocomDataAggregationEngine\RadiocomDataAggregationEngine\RadiocomDataAggregationEngine.csproj](../projects/RadiocomDataAggregationEngine.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (2)"]
        P1["<b>📦&nbsp;RadiocomDataAggregationEngine.csproj</b><br/><small>net6.0</small>"]
        P7["<b>📦&nbsp;Czf.Radiocom.Aggregation.App.csproj</b><br/><small>net10.0</small>"]
        click P1 "../projects/RadiocomDataAggregationEngine.md"
        click P7 "../projects/Czf.Radiocom.Aggregation.App.md"
    end
    subgraph current["Czf.Radiocom.Repository.csproj"]
        MAIN["<b>📦&nbsp;Czf.Radiocom.Repository.csproj</b><br/><small>net6.0</small>"]
        click MAIN "../projects/Czf.Radiocom.Repository.md"
    end
    subgraph downstream["Dependencies (2)"]
        P9["<b>📦&nbsp;Czf.Radiocom.Shared.csproj</b><br/><small>net6.0</small>"]
        P3["<b>📦&nbsp;Czf.Radiocom.Aggregation.Contracts.csproj</b><br/><small>net6.0</small>"]
        click P9 "../projects/Czf.Radiocom.Shared.md"
        click P3 "../projects/Czf.Radiocom.Aggregation.Contracts.md"
    end
    P1 --> MAIN
    P7 --> MAIN
    MAIN --> P9
    MAIN --> P3

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 8 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 417 |  |
| ***Total APIs Analyzed*** | ***425*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| Azure.Identity | 1.3.0 | 1.21.0 | 🔵 Optional | NuGet package contains security vulnerability |
| Azure.Identity | 1.3.0 | — | 🔵 Optional | NuGet package is deprecated |
| Azure.Storage.Queues | 12.6.0 | 12.28.2 | 🔵 Optional | NuGet package contains security vulnerability |
| Microsoft.Extensions.Logging.Abstractions | 3.1.13 | 11.0.1 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.Extensions.Options | 3.1.13 | 11.0.1 | 🟡 Potential | NuGet package upgrade is recommended |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

