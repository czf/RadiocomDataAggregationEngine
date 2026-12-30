# Czf.Radiocom.Tests\Czf.Radiocom.Tests.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net6.0
- **Proposed Target Framework:** net11.0
- **SDK-style**: True
- **Project Kind:** DotNetCoreApp
- **Dependencies**: 5
- **Dependants**: 0
- **Number of Files**: 4
- **Number of Files with Incidents**: 1
- **Lines of Code**: 123
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

## Related Projects

**Depends on (5)** — projects this one references:

- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Aggregation.Cache\Czf.Radiocom.Aggregation.Cache.csproj](../projects/Czf.Radiocom.Aggregation.Cache.md)
- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Aggregation.Contracts\Czf.Radiocom.Aggregation.Contracts.csproj](../projects/Czf.Radiocom.Aggregation.Contracts.md)
- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Aggregation.Entities\Czf.Radiocom.Aggregation.Entities.csproj](../projects/Czf.Radiocom.Aggregation.Entities.md)
- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Event.Repository\Czf.Radiocom.Event.Repository.csproj](../projects/Czf.Radiocom.Event.Repository.md)
- [C:\dev\solutions\RadiocomDataAggregationEngine\RadiocomDataAggregationEngine\RadiocomDataAggregationEngine.csproj](../projects/RadiocomDataAggregationEngine.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["Czf.Radiocom.Tests.csproj"]
        MAIN["<b>📦&nbsp;Czf.Radiocom.Tests.csproj</b><br/><small>net6.0</small>"]
        click MAIN "../projects/Czf.Radiocom.Tests.md"
    end
    subgraph downstream["Dependencies (5)"]
        P4["<b>📦&nbsp;Czf.Radiocom.Aggregation.Entities.csproj</b><br/><small>net6.0</small>"]
        P2["<b>📦&nbsp;Czf.Radiocom.Event.Repository.csproj</b><br/><small>net6.0</small>"]
        P1["<b>📦&nbsp;RadiocomDataAggregationEngine.csproj</b><br/><small>net6.0</small>"]
        P3["<b>📦&nbsp;Czf.Radiocom.Aggregation.Contracts.csproj</b><br/><small>net6.0</small>"]
        P6["<b>📦&nbsp;Czf.Radiocom.Aggregation.Cache.csproj</b><br/><small>net6.0</small>"]
        click P4 "../projects/Czf.Radiocom.Aggregation.Entities.md"
        click P2 "../projects/Czf.Radiocom.Event.Repository.md"
        click P1 "../projects/RadiocomDataAggregationEngine.md"
        click P3 "../projects/Czf.Radiocom.Aggregation.Contracts.md"
        click P6 "../projects/Czf.Radiocom.Aggregation.Cache.md"
    end
    MAIN --> P4
    MAIN --> P2
    MAIN --> P1
    MAIN --> P3
    MAIN --> P6

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 167 |  |
| ***Total APIs Analyzed*** | ***167*** |  |

