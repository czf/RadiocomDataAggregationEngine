# Czf.Radiocom.Shared.Contracts\Czf.Radiocom.Shared.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net6.0
- **Proposed Target Framework:** net11.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 0
- **Dependants**: 2
- **Number of Files**: 2
- **Number of Files with Incidents**: 2
- **Lines of Code**: 51
- **Estimated LOC to modify**: 3+ (at least 5.9% of the project)

## Related Projects

**Depended on by (2)** — projects that reference this one:

- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Event.Repository\Czf.Radiocom.Event.Repository.csproj](../projects/Czf.Radiocom.Event.Repository.md)
- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Repository\Czf.Radiocom.Repository.csproj](../projects/Czf.Radiocom.Repository.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (2)"]
        P2["<b>📦&nbsp;Czf.Radiocom.Event.Repository.csproj</b><br/><small>net6.0</small>"]
        P8["<b>📦&nbsp;Czf.Radiocom.Repository.csproj</b><br/><small>net6.0</small>"]
        click P2 "../projects/Czf.Radiocom.Event.Repository.md"
        click P8 "../projects/Czf.Radiocom.Repository.md"
    end
    subgraph current["Czf.Radiocom.Shared.csproj"]
        MAIN["<b>📦&nbsp;Czf.Radiocom.Shared.csproj</b><br/><small>net6.0</small>"]
        click MAIN "../projects/Czf.Radiocom.Shared.md"
    end
    P2 --> MAIN
    P8 --> MAIN

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 3 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 25 |  |
| ***Total APIs Analyzed*** | ***28*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| Microsoft.Extensions.Options | 3.1.13 | 11.0.1 | 🟡 Potential | NuGet package upgrade is recommended |
| System.Data.SqlClient | 4.8.2 | 4.9.1 | 🔵 Optional | NuGet package contains security vulnerability |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

