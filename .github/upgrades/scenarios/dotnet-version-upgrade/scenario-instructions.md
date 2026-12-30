# .NET Version Upgrade

## Preferences
- **Flow Mode**: Automatic
- **Target Framework**: net11.0
- **Assessment Scope**: Entire solution (`C:\dev\solutions\RadiocomDataAggregationEngine\RadiocomDataAggregationEngine.sln`)
- **Commit Strategy**: Single Commit at End
- **Branch Sync**: Auto (Merge)
- **Continuation**: User reconfirmed continuing the .NET 11 upgrade after workflow recovery (2026-12-28).
- **Azure.Storage.Queues**: Align the Repository project's direct reference to 12.21.0, matching the version already resolved transitively by the Function App (user-selected 2026-12-28).
- **Azure Tables production service**: Production uses Azure Table Storage only; proceed with the Azure.Data.Tables migration (user-confirmed 2026-12-29).

## Upgrade Parameters
- **Input Mode**: solution
- **Paths**: `C:\dev\solutions\RadiocomDataAggregationEngine\RadiocomDataAggregationEngine.sln`
- **Target Framework**: net11.0

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

### Project Structure
- Package Management: Central Package Management

### Compatibility
- Unsupported Packages: Resolve Inline (1 incompatible package)
- Unsupported API Handling: Fix Inline

## Strategy
**Selected**: All-at-Once
**Rationale**: User-selected atomic upgrade for this 9-project modern .NET solution.

### Execution Constraints
- Upgrade all nine projects to net11.0 together; do not order work by dependency tiers.
- Centralize NuGet package versions in `Directory.Packages.props` as part of the migration.
- Resolve the assessed package and API compatibility issues inline, including the reported vulnerabilities.
- Build the full solution and run applicable existing tests after the atomic changes.

## Source Control
- **Source Branch**: upgrade-dotnet-10
- **Working Branch**: upgrade-dotnet-11
- **Pending Work**: The user confirmed stashing. Git recorded stash `Pre .NET 11 upgrade`; removal of untracked `upgrade-assistant.clef` failed, so it remains in the working tree and was not modified or staged.
