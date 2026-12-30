# Czf.Radiocom.Event.Repository\Czf.Radiocom.Event.Repository.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net6.0
- **Proposed Target Framework:** net11.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 3
- **Dependants**: 2
- **Number of Files**: 5
- **Number of Files with Incidents**: 1
- **Lines of Code**: 165
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

## Related Projects

**Depends on (3)** — projects this one references:

- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Aggregation.Contracts\Czf.Radiocom.Aggregation.Contracts.csproj](../projects/Czf.Radiocom.Aggregation.Contracts.md)
- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Aggregation.Entities\Czf.Radiocom.Aggregation.Entities.csproj](../projects/Czf.Radiocom.Aggregation.Entities.md)
- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Shared.Contracts\Czf.Radiocom.Shared.csproj](../projects/Czf.Radiocom.Shared.md)

**Depended on by (2)** — projects that reference this one:

- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Tests\Czf.Radiocom.Tests.csproj](../projects/Czf.Radiocom.Tests.md)
- [C:\dev\solutions\RadiocomDataAggregationEngine\RadiocomDataAggregationEngine\RadiocomDataAggregationEngine.csproj](../projects/RadiocomDataAggregationEngine.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (2)"]
        P1["<b>📦&nbsp;RadiocomDataAggregationEngine.csproj</b><br/><small>net6.0</small>"]
        P5["<b>📦&nbsp;Czf.Radiocom.Tests.csproj</b><br/><small>net6.0</small>"]
        click P1 "../projects/RadiocomDataAggregationEngine.md"
        click P5 "../projects/Czf.Radiocom.Tests.md"
    end
    subgraph current["Czf.Radiocom.Event.Repository.csproj"]
        MAIN["<b>📦&nbsp;Czf.Radiocom.Event.Repository.csproj</b><br/><small>net6.0</small>"]
        click MAIN "../projects/Czf.Radiocom.Event.Repository.md"
    end
    subgraph downstream["Dependencies (3)"]
        P4["<b>📦&nbsp;Czf.Radiocom.Aggregation.Entities.csproj</b><br/><small>net6.0</small>"]
        P9["<b>📦&nbsp;Czf.Radiocom.Shared.csproj</b><br/><small>net6.0</small>"]
        P3["<b>📦&nbsp;Czf.Radiocom.Aggregation.Contracts.csproj</b><br/><small>net6.0</small>"]
        click P4 "../projects/Czf.Radiocom.Aggregation.Entities.md"
        click P9 "../projects/Czf.Radiocom.Shared.md"
        click P3 "../projects/Czf.Radiocom.Aggregation.Contracts.md"
    end
    P1 --> MAIN
    P5 --> MAIN
    MAIN --> P4
    MAIN --> P9
    MAIN --> P3

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 113 |  |
| ***Total APIs Analyzed*** | ***113*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| Microsoft.Extensions.Options | 3.1.13 | 11.0.1 | 🟡 Potential | NuGet package upgrade is recommended |
| System.Data.SqlClient | 4.8.2 | 4.9.1 | 🔵 Optional | NuGet package contains security vulnerability |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

