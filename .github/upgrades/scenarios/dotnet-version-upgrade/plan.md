# .NET Version Upgrade Plan

## Overview

**Target**: Upgrade all solution projects to .NET 11.
**Scope**: All 9 SDK-style projects (8 currently on .NET 6 and the Function App on .NET 10), covering approximately 2,530 lines of code. The Function App remains on the isolated worker model.

### Selected Strategy
**All-At-Once** — All projects upgraded simultaneously in a single operation.
**Rationale**: User-selected atomic upgrade for this 9-project modern .NET solution.

**Project group — all upgraded together**:
- Czf.Radiocom.Aggregation.App
- Czf.Radiocom.Aggregation.Cache
- Czf.Radiocom.Aggregation.Contracts
- Czf.Radiocom.Aggregation.Entities
- Czf.Radiocom.Event.Repository
- Czf.Radiocom.Repository
- Czf.Radiocom.Shared
- Czf.Radiocom.Tests
- RadiocomDataAggregationEngine

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | User-selected atomic upgrade for this 9-project modern .NET solution. |
| Package Management | Central Package Management | Centralize package versions across the nine SDK-style projects. |
| Unsupported Packages | Resolve Inline | The assessment reports one package compatibility issue, small enough to handle without deferring work. |
| Unsupported API Handling | Fix Inline | The three reported SQL client API incompatibilities are localized to one shared connection-factory file. |

## Tasks

### 01-sdk-prerequisites: Verify .NET 11 SDK prerequisites

Confirm the .NET 11 SDK is available and that no `global.json` pins the solution to an incompatible SDK. These prerequisite checks have been performed during assessment and should be recorded with their evidence before package or project changes begin.

**Done when**: The required SDK is available and no incompatible SDK pin blocks the solution.

### 02-central-package-management: Centralize NuGet package versions

Add Central Package Management for all nine SDK-style projects before changing target frameworks. Move direct package version declarations into the solution-level `Directory.Packages.props` while preserving the package versions and dependency resolution currently used by each project.

**Done when**: Direct package references use the central version declarations, no unintended version changes or restore conflicts are introduced, and the solution restores and builds with its current target frameworks.

### 03-upgrade-solution-net11: Upgrade all projects to .NET 11

Retarget all nine projects to `net11.0` together and resolve the framework, package, and source-compatibility findings in the same atomic upgrade. This includes updating vulnerable packages, replacing deprecated `Microsoft.Azure.Cosmos.Table` usage with the assessed `Azure.Data.Tables` replacement where it is used, and resolving the source-incompatible SQL client usages in the shared connection factory. Preserve the Function App's isolated worker model, triggers, and behavior. Review the assessment's runtime behavior notices during implementation; do not broaden them into changes without evidence of an impact.

**Done when**: All nine projects target .NET 11; assessed package and API compatibility issues are resolved inline; the vulnerable package findings are addressed; the full solution builds without errors or warnings; and all applicable existing tests pass.
