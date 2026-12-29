# Czf.Radiocom.Aggregation.App\Czf.Radiocom.Aggregation.App.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net10.0
- **Proposed Target Framework:** net11.0
- **SDK-style**: True
- **Project Kind:** AzureFunctions
- **Dependencies**: 3
- **Dependants**: 0
- **Number of Files**: 13
- **Number of Files with Incidents**: 2
- **Lines of Code**: 463
- **Estimated LOC to modify**: 1+ (at least 0.2% of the project)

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
        MAIN["<b>📦&nbsp;Czf.Radiocom.Aggregation.App.csproj</b><br/><small>net10.0</small>"]
        click MAIN "../projects/Czf.Radiocom.Aggregation.App.md"
    end
    subgraph downstream["Dependencies (3)"]
        P1["<b>📦&nbsp;RadiocomDataAggregationEngine.csproj</b><br/><small>net6.0</small>"]
        P8["<b>📦&nbsp;Czf.Radiocom.Repository.csproj</b><br/><small>net6.0</small>"]
        P6["<b>📦&nbsp;Czf.Radiocom.Aggregation.Cache.csproj</b><br/><small>net6.0</small>"]
        click P1 "../projects/RadiocomDataAggregationEngine.md"
        click P8 "../projects/Czf.Radiocom.Repository.md"
        click P6 "../projects/Czf.Radiocom.Aggregation.Cache.md"
    end
    MAIN --> P1
    MAIN --> P8
    MAIN --> P6

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 1 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 892 |  |
| ***Total APIs Analyzed*** | ***893*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| Microsoft.AspNetCore.Mvc.NewtonsoftJson | 10.0.16 | 11.0.1 | 🟡 Potential | NuGet package upgrade is recommended |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

