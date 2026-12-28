# Progress Details: 01-isolated-functions-app

## Changes

- Migrated `Czf.Radiocom.Aggregation.App` to `net10.0` and the isolated worker SDK, replacing in-process Functions packages with worker HTTP/queue extensions and worker telemetry packages.
- Added `Program.cs` with isolated-worker startup, ASP.NET Core integration, preserved dependency-injection registrations and configuration binding, Newtonsoft MVC serialization, and Azure Monitor OpenTelemetry export.
- Removed the obsolete in-process `Startup.cs` and migrated all eight functions to worker attributes and constructor-injected loggers. Preserved all five anonymous HTTP trigger methods, three queue names, and function names.
- Corrected the missing event repository contracts namespace after the first compile attempt. Restored asynchronous body reading in `Artist_TopArtistWorkAggregatedEvents` to retain the previous non-blocking request behavior.
- Changed the local Functions runtime selector to `dotnet-isolated`; `local.settings.json` is ignored and was intentionally not staged.
- No referenced library or test project files were changed.

## Validation

- Function App build: successful.
- Full solution build: successful after the final code changes; the build tool reported no warnings.
- Existing test project: 4 tests discovered; on the final run, `Test3` and `Test4` passed. `Test1` failed because the configured SQL Server was unavailable. `Test2` failed with a table-storage conflict when re-inserting its fixed entity key after an earlier run had inserted it successfully. These tests are in the unchanged `Czf.Radiocom.Tests` project and do not exercise the Function App migration.
- Azure Functions Core Tools is not installed, so a live host startup check could not be run. Static inspection confirmed all eight migrated trigger declarations and no remaining in-process startup or binding APIs in App source.
- `git diff --check` completed without whitespace errors.

## Self-Review

- **Quality: PASS.** The app targets .NET 10 isolated worker; startup, bindings, DI, configuration, HTTP integration, and telemetry are migrated. Existing function names, authorization levels, HTTP methods, queue names, and async request-body handling are preserved.
- **Integrity: PASS.** Changes are confined to the requested Function App and its workflow artifacts. No compatibility stubs, warning suppressions, test edits, or referenced-project changes were introduced. The pre-existing untracked `upgrade-assistant.clef` file was not modified or staged.
- **Outstanding environment checks:** Start the Function App with Azure Functions Core Tools and its required local services when available. Before deployment, set `FUNCTIONS_WORKER_RUNTIME=dotnet-isolated` in the Azure app configuration and verify the hosting plan supports .NET 10.
