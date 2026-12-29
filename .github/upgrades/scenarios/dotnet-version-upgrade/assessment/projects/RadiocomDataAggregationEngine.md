# RadiocomDataAggregationEngine\RadiocomDataAggregationEngine.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net6.0
- **Proposed Target Framework:** net11.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 4
- **Dependants**: 2
- **Number of Files**: 9
- **Number of Files with Incidents**: 1
- **Lines of Code**: 346
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

## Related Projects

**Depends on (4)** — projects this one references:

- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Aggregation.Contracts\Czf.Radiocom.Aggregation.Contracts.csproj](../projects/Czf.Radiocom.Aggregation.Contracts.md)
- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Aggregation.Entities\Czf.Radiocom.Aggregation.Entities.csproj](../projects/Czf.Radiocom.Aggregation.Entities.md)
- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Event.Repository\Czf.Radiocom.Event.Repository.csproj](../projects/Czf.Radiocom.Event.Repository.md)
- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Repository\Czf.Radiocom.Repository.csproj](../projects/Czf.Radiocom.Repository.md)

**Depended on by (2)** — projects that reference this one:

- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Aggregation.App\Czf.Radiocom.Aggregation.App.csproj](../projects/Czf.Radiocom.Aggregation.App.md)
- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Tests\Czf.Radiocom.Tests.csproj](../projects/Czf.Radiocom.Tests.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (2)"]
        P5["<b>📦&nbsp;Czf.Radiocom.Tests.csproj</b><br/><small>net6.0</small>"]
        P7["<b>📦&nbsp;Czf.Radiocom.Aggregation.App.csproj</b><br/><small>net10.0</small>"]
        click P5 "../projects/Czf.Radiocom.Tests.md"
        click P7 "../projects/Czf.Radiocom.Aggregation.App.md"
    end
    subgraph current["RadiocomDataAggregationEngine.csproj"]
        MAIN["<b>📦&nbsp;RadiocomDataAggregationEngine.csproj</b><br/><small>net6.0</small>"]
        click MAIN "../projects/RadiocomDataAggregationEngine.md"
    end
    subgraph downstream["Dependencies (4)"]
        P4["<b>📦&nbsp;Czf.Radiocom.Aggregation.Entities.csproj</b><br/><small>net6.0</small>"]
        P2["<b>📦&nbsp;Czf.Radiocom.Event.Repository.csproj</b><br/><small>net6.0</small>"]
        P3["<b>📦&nbsp;Czf.Radiocom.Aggregation.Contracts.csproj</b><br/><small>net6.0</small>"]
        P8["<b>📦&nbsp;Czf.Radiocom.Repository.csproj</b><br/><small>net6.0</small>"]
        click P4 "../projects/Czf.Radiocom.Aggregation.Entities.md"
        click P2 "../projects/Czf.Radiocom.Event.Repository.md"
        click P3 "../projects/Czf.Radiocom.Aggregation.Contracts.md"
        click P8 "../projects/Czf.Radiocom.Repository.md"
    end
    P5 --> MAIN
    P7 --> MAIN
    MAIN --> P4
    MAIN --> P2
    MAIN --> P3
    MAIN --> P8

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 185 |  |
| ***Total APIs Analyzed*** | ***185*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| Microsoft.Azure.Cosmos.Table | 1.0.8 | — | 🔵 Optional | NuGet package is deprecated |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

