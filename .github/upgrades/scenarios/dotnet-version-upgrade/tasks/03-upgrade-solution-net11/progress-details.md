# Progress Details — 03-upgrade-solution-net11

## Changes completed

- Retargeted all nine projects to `net11.0`, including the isolated Functions app, as one atomic upgrade.
- Finalized central package versions and converted project package references to CPM. Updated `Azure.Identity` and ASP.NET Core Newtonsoft.Json integration, replaced `System.Data.SqlClient` with `Microsoft.Data.SqlClient`, and pinned patched `Microsoft.Bcl.Cryptography` 10.0.16 to resolve the transitive advisory. Removed redundant framework-provided Microsoft.Extensions package references.
- Migrated all four Azure Table cache implementations and the direct-using test project to `Azure.Data.Tables` 12.13.0. Preserved the table/key/property/JSON contracts and connection-string authentication. Single-partition write batches remain transactional; cross-partition time-series retrieval now uses bounded concurrent point reads. Added local-emulator JSON/timestamp round-trip assertions.
- Preserved the existing SQL token authentication path. Production SQL certificate/encryption configuration remains to be verified because the deployed connection strings are unavailable.

## Validation

- Full solution build: **passed**, no warnings or errors.
- Vulnerability audit: **no vulnerable packages found** after the SqlClient transitive dependency pin.
- Existing test project: **3 passed, 1 failed**. `Test1` cannot connect to the local SQL Server (`Server=.;Database=radiocom`); this is an unavailable external test dependency, not a successful test. Table-storage tests `Test2`–`Test4` passed against the local development storage emulator.
- `git diff` reports an LF/CRLF warning for `Czf.Radiocom.Tests/Tests.cs`; no line-ending or encoding normalization was performed.

## Outstanding environment follow-up

- Re-run `Test1` where the expected SQL Server/database is available.
- Validate deployed SQL endpoint certificates with Microsoft.Data.SqlClient's encryption-by-default behavior.
- Production Azure Table credentials/network were not exercised. Production storage was confirmed as Azure Table Storage, so the Cosmos Table session-token difference is not applicable.

`upgrade-assistant.clef` remains untracked and untouched; no commit has been made.

## Self-review

Reviewed the complete source and project-file diff. The migrated caches retain the public interfaces, table/partition/row keys, persisted property names and JSON representation; point-read concurrency is capped at 50 and write transactions remain within one partition. The SQL factory preserves its existing authentication path. Framework/package changes are scoped to the selected upgrade. No additional code defects or unintended edits were found. `git diff --check` reported no whitespace errors; the existing LF/CRLF warning is documented above.
