# C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Aggregation.Contracts\Czf.Radiocom.Aggregation.Contracts.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net6.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 0
- **Dependants**: 5
- **Number of Files**: 16
- **Number of Files with Incidents**: 1
- **Lines of Code**: 206
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

## Related Projects

**Depended on by (5)** — projects that reference this one:

- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Aggregation.Cache\Czf.Radiocom.Aggregation.Cache.csproj](../projects/Czf.Radiocom.Aggregation.Cache.md)
- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Aggregation.Entities\Czf.Radiocom.Aggregation.Entities.csproj](../projects/Czf.Radiocom.Aggregation.Entities.md)
- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Event.Repository\Czf.Radiocom.Event.Repository.csproj](../projects/Czf.Radiocom.Event.Repository.md)
- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Repository\Czf.Radiocom.Repository.csproj](../projects/Czf.Radiocom.Repository.md)
- [C:\dev\solutions\RadiocomDataAggregationEngine\RadiocomDataAggregationEngine\RadiocomDataAggregationEngine.csproj](../projects/RadiocomDataAggregationEngine.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (5)"]
        P2["<b>📦&nbsp;Czf.Radiocom.Aggregation.Cache.csproj</b><br/><small>net6.0</small>"]
        P3["<b>📦&nbsp;Czf.Radiocom.Repository.csproj</b><br/><small>net6.0</small>"]
        P4["<b>📦&nbsp;RadiocomDataAggregationEngine.csproj</b><br/><small>net6.0</small>"]
        P6["<b>📦&nbsp;Czf.Radiocom.Aggregation.Entities.csproj</b><br/><small>net6.0</small>"]
        P8["<b>📦&nbsp;Czf.Radiocom.Event.Repository.csproj</b><br/><small>net6.0</small>"]
        click P2 "../projects/Czf.Radiocom.Aggregation.Cache.md"
        click P3 "../projects/Czf.Radiocom.Repository.md"
        click P4 "../projects/RadiocomDataAggregationEngine.md"
        click P6 "../projects/Czf.Radiocom.Aggregation.Entities.md"
        click P8 "../projects/Czf.Radiocom.Event.Repository.md"
    end
    subgraph current["Czf.Radiocom.Aggregation.Contracts.csproj"]
        MAIN["<b>📦&nbsp;Czf.Radiocom.Aggregation.Contracts.csproj</b><br/><small>net6.0</small>"]
        click MAIN "../projects/Czf.Radiocom.Aggregation.Contracts.md"
    end
    P2 --> MAIN
    P3 --> MAIN
    P4 --> MAIN
    P6 --> MAIN
    P8 --> MAIN

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 119 |  |
| ***Total APIs Analyzed*** | ***119*** |  |

## Project Package References

| Package | Type | Current Version | Suggested Version | Description |
| :--- | :---: | :---: | :---: | :--- |

