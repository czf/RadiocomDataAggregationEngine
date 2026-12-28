# Azure Functions Upgrade Plan

## Overview

**Target**: Migrate `Czf.Radiocom.Aggregation.App` from the in-process Azure Functions model on .NET 6 to the isolated worker model on .NET 10.
**Scope**: One Function App project; its referenced projects remain unchanged.

### Selected Strategy
**All-at-Once** — Upgrade all projects in the selected scope together in one operation.
**Rationale**: Only one project is explicitly in scope, so a dependency-tier migration would add no value.

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | Only one project is explicitly in scope, so a dependency-tier migration would add no value. |
| Unsupported API Handling | Fix Inline | The assessment found four binary-incompatible `ConfigurationBinder.GetValue` call sites in the app's startup file. |
| Nullable Reference Types | Leave Disabled | The app migration is focused on the worker model and target framework; enabling nullable would add unrelated code changes. |

## Tasks

### 01-isolated-functions-app: Migrate the Function App to isolated .NET 10

Migrate only `Czf.Radiocom.Aggregation.App` from `net6.0` and the in-process Functions SDK to `net10.0` with the isolated worker model. The assessment identifies the in-process startup hook, required worker package replacements, four binary-incompatible `ConfigurationBinder.GetValue` call sites in `Startup.cs`, and the need to enable the isolated worker model and Application Insights integration.

Research the existing queue and HTTP function entry points, dependency-injection registrations, configuration keys, `host.json`, and local/runtime settings before changing them. Preserve function names, trigger names and behavior, and configuration semantics. Keep project and package changes limited to the Function App; if a referenced net6.0 library blocks the app build, report that scope conflict instead of changing the library.

**Done when**: The Function App targets .NET 10 and uses the isolated worker model with the in-process startup and binding APIs removed; the assessed API incompatibilities are resolved; the existing functions' names and trigger behavior are preserved; the app and full solution build successfully; and all applicable existing tests pass.
