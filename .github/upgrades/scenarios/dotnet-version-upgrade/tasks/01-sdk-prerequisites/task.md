# 01-sdk-prerequisites: Verify .NET 11 SDK prerequisites

Confirm the .NET 11 SDK is available and that no `global.json` pins the solution to an incompatible SDK. These prerequisite checks have been performed during assessment and should be recorded with their evidence before package or project changes begin.

## Research Findings

- Scope: `RadiocomDataAggregationEngine.sln` contains nine SDK-style .NET projects; eight currently target `net6.0`, and `Czf.Radiocom.Aggregation.App` targets `net10.0`.
- `validate_dotnet_sdk_installation` reports a compatible .NET 11 SDK.
- `validate_dotnet_sdk_in_globaljson` reports no `global.json` configuration to constrain SDK selection.
- No project or package files need changes for this prerequisite task.

**Done when**: The required SDK is available and no incompatible SDK pin blocks the solution.
