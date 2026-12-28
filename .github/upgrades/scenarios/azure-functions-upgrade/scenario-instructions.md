# Azure Functions Upgrade

## Preferences
- **Flow Mode**: Automatic
- **Target Framework**: net10.0
- **Commit Strategy**: Single Commit at End (execution override; pre-initialization value remains recorded below)

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

### Compatibility
- Unsupported API Handling: Fix Inline

### Modernization
- Nullable Reference Types: Leave Disabled

## Strategy
**Selected**: All-at-Once
**Rationale**: Only the explicitly scoped Function App is being migrated; its referenced projects remain unchanged.

### Execution Constraints
- Limit source and project-file changes to Czf.Radiocom.Aggregation.App; leave referenced project files and package references unchanged.
- Migrate the in-process startup and bindings to the .NET 10 isolated worker model while preserving function names, trigger behavior, dependency injection, and configuration.
- Apply the four assessed ConfigurationBinder compatibility fixes inline and keep nullable reference types disabled.
- Validate the app, then run a solution build and all applicable existing tests after code changes.

## Source Control
- **Source Branch**: main
- **Working Branch**: upgrade-dotnet-10
- **Commit Strategy**: After Each Task
- **Branch Sync**: Auto (Merge)
- **Pending Work**: Stashed before branch creation; `upgrade-assistant.clef` remains in the worktree because Git could not unlink it during stash.
