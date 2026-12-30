# Projects Relationship Graph

[← Back to the assessment index](../assessment.md)

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>📦&nbsp;Czf.Radiocom.Aggregation.App.csproj</b><br/><small>net6.0</small>"]
    P2["<b>📦&nbsp;Czf.Radiocom.Aggregation.Cache.csproj</b><br/><small>net6.0</small>"]
    P3["<b>📦&nbsp;Czf.Radiocom.Repository.csproj</b><br/><small>net6.0</small>"]
    P4["<b>📦&nbsp;RadiocomDataAggregationEngine.csproj</b><br/><small>net6.0</small>"]
    P5["<b>📦&nbsp;Czf.Radiocom.Aggregation.Contracts.csproj</b><br/><small>net6.0</small>"]
    P6["<b>📦&nbsp;Czf.Radiocom.Aggregation.Entities.csproj</b><br/><small>net6.0</small>"]
    P7["<b>📦&nbsp;Czf.Radiocom.Shared.csproj</b><br/><small>net6.0</small>"]
    P8["<b>📦&nbsp;Czf.Radiocom.Event.Repository.csproj</b><br/><small>net6.0</small>"]
    P1 --> P2
    P1 --> P3
    P1 --> P4
    P2 --> P5
    P2 --> P6
    P3 --> P5
    P3 --> P7
    P4 --> P5
    P4 --> P6
    P4 --> P8
    P4 --> P3
    P6 --> P5
    P8 --> P5
    P8 --> P6
    P8 --> P7
    click P1 "projects/Czf.Radiocom.Aggregation.App.md"
    click P2 "projects/Czf.Radiocom.Aggregation.Cache.md"
    click P3 "projects/Czf.Radiocom.Repository.md"
    click P4 "projects/RadiocomDataAggregationEngine.md"
    click P5 "projects/Czf.Radiocom.Aggregation.Contracts.md"
    click P6 "projects/Czf.Radiocom.Aggregation.Entities.md"
    click P7 "projects/Czf.Radiocom.Shared.md"
    click P8 "projects/Czf.Radiocom.Event.Repository.md"

```

