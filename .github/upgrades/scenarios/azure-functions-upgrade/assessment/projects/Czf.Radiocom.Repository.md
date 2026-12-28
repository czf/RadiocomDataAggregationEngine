# C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Repository\Czf.Radiocom.Repository.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net6.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 2
- **Dependants**: 2
- **Number of Files**: 13
- **Number of Files with Incidents**: 2
- **Lines of Code**: 546
- **Estimated LOC to modify**: 8+ (at least 1.5% of the project)

## Related Projects

**Depends on (2)** — projects this one references:

- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Aggregation.Contracts\Czf.Radiocom.Aggregation.Contracts.csproj](../projects/Czf.Radiocom.Aggregation.Contracts.md)
- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Shared.Contracts\Czf.Radiocom.Shared.csproj](../projects/Czf.Radiocom.Shared.md)

**Depended on by (2)** — projects that reference this one:

- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Aggregation.App\Czf.Radiocom.Aggregation.App.csproj](../projects/Czf.Radiocom.Aggregation.App.md)
- [C:\dev\solutions\RadiocomDataAggregationEngine\RadiocomDataAggregationEngine\RadiocomDataAggregationEngine.csproj](../projects/RadiocomDataAggregationEngine.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (2)"]
        P1["<b>📦&nbsp;Czf.Radiocom.Aggregation.App.csproj</b><br/><small>net6.0</small>"]
        P4["<b>📦&nbsp;RadiocomDataAggregationEngine.csproj</b><br/><small>net6.0</small>"]
        click P1 "../projects/Czf.Radiocom.Aggregation.App.md"
        click P4 "../projects/RadiocomDataAggregationEngine.md"
    end
    subgraph current["Czf.Radiocom.Repository.csproj"]
        MAIN["<b>📦&nbsp;Czf.Radiocom.Repository.csproj</b><br/><small>net6.0</small>"]
        click MAIN "../projects/Czf.Radiocom.Repository.md"
    end
    subgraph downstream["Dependencies (2)"]
        P5["<b>📦&nbsp;Czf.Radiocom.Aggregation.Contracts.csproj</b><br/><small>net6.0</small>"]
        P7["<b>📦&nbsp;Czf.Radiocom.Shared.csproj</b><br/><small>net6.0</small>"]
        click P5 "../projects/Czf.Radiocom.Aggregation.Contracts.md"
        click P7 "../projects/Czf.Radiocom.Shared.md"
    end
    P1 --> MAIN
    P4 --> MAIN
    MAIN --> P5
    MAIN --> P7

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 8 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 417 |  |
| ***Total APIs Analyzed*** | ***425*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| Azure.Identity | 1.3.0 | 1.21.0 | 🔵 Optional | NuGet package contains security vulnerability |
| Azure.Identity | 1.3.0 | — | 🔵 Optional | NuGet package is deprecated |
| Azure.Storage.Queues | 12.6.0 | 12.28.2 | 🔵 Optional | NuGet package contains security vulnerability |
| Microsoft.Extensions.Logging.Abstractions | 3.1.13 | 10.0.16 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.Extensions.Options | 3.1.13 | 10.0.16 | 🟡 Potential | NuGet package upgrade is recommended |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

## Project Package References

| Package | Type | Current Version | Suggested Version | Description |
| :--- | :---: | :---: | :---: | :--- |
| Azure.Core | 🔗*Transitive* | 1.8.1 |  | ✅Compatible |
| Azure.Identity | Explicit | 1.3.0 | 1.21.0 | NuGet package contains security vulnerability |
| Azure.Storage.Common | 🔗*Transitive* | 12.7.0 |  | ✅Compatible |
| Azure.Storage.Queues | Explicit | 12.6.0 | 12.28.2 | NuGet package contains security vulnerability |
| Dapper | Explicit | 2.0.78 |  | ✅Compatible |
| Microsoft.Azure.Services.AppAuthentication | 🔗*Transitive* | 1.6.0 |  | ✅Compatible |
| Microsoft.Bcl.AsyncInterfaces | 🔗*Transitive* | 1.0.0 |  | ✅Compatible |
| Microsoft.CSharp | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| Microsoft.Extensions.DependencyInjection.Abstractions | 🔗*Transitive* | 3.1.13 |  | ✅Compatible |
| Microsoft.Extensions.Logging.Abstractions | Explicit | 3.1.13 | 10.0.16 | NuGet package upgrade is recommended |
| Microsoft.Extensions.Options | Explicit | 3.1.13 | 10.0.16 | NuGet package upgrade is recommended |
| Microsoft.Extensions.Primitives | 🔗*Transitive* | 3.1.13 |  | ✅Compatible |
| Microsoft.Identity.Client | 🔗*Transitive* | 4.22.0 |  | ✅Compatible |
| Microsoft.Identity.Client.Extensions.Msal | 🔗*Transitive* | 2.16.5 |  | ✅Compatible |
| Microsoft.IdentityModel.Clients.ActiveDirectory | 🔗*Transitive* | 5.2.0 |  | ✅Compatible |
| Microsoft.NETCore.Platforms | 🔗*Transitive* | 3.1.0 |  | ✅Compatible |
| Microsoft.NETCore.Targets | 🔗*Transitive* | 1.1.0 |  | ✅Compatible |
| Microsoft.Win32.Primitives | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| Microsoft.Win32.Registry | 🔗*Transitive* | 4.7.0 |  | ✅Compatible |
| NETStandard.Library | 🔗*Transitive* | 1.6.1 |  | ✅Compatible |
| runtime.debian.8-x64.runtime.native.System.Security.Cryptography.OpenSsl | 🔗*Transitive* | 4.3.2 |  | ✅Compatible |
| runtime.fedora.23-x64.runtime.native.System.Security.Cryptography.OpenSsl | 🔗*Transitive* | 4.3.2 |  | ✅Compatible |
| runtime.fedora.24-x64.runtime.native.System.Security.Cryptography.OpenSsl | 🔗*Transitive* | 4.3.2 |  | ✅Compatible |
| runtime.native.System | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| runtime.native.System.Data.SqlClient.sni | 🔗*Transitive* | 4.7.0 |  | ✅Compatible |
| runtime.native.System.IO.Compression | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| runtime.native.System.Net.Http | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| runtime.native.System.Security.Cryptography.Apple | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| runtime.native.System.Security.Cryptography.OpenSsl | 🔗*Transitive* | 4.3.2 |  | ✅Compatible |
| runtime.opensuse.13.2-x64.runtime.native.System.Security.Cryptography.OpenSsl | 🔗*Transitive* | 4.3.2 |  | ✅Compatible |
| runtime.opensuse.42.1-x64.runtime.native.System.Security.Cryptography.OpenSsl | 🔗*Transitive* | 4.3.2 |  | ✅Compatible |
| runtime.osx.10.10-x64.runtime.native.System.Security.Cryptography.Apple | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| runtime.osx.10.10-x64.runtime.native.System.Security.Cryptography.OpenSsl | 🔗*Transitive* | 4.3.2 |  | ✅Compatible |
| runtime.rhel.7-x64.runtime.native.System.Security.Cryptography.OpenSsl | 🔗*Transitive* | 4.3.2 |  | ✅Compatible |
| runtime.ubuntu.14.04-x64.runtime.native.System.Security.Cryptography.OpenSsl | 🔗*Transitive* | 4.3.2 |  | ✅Compatible |
| runtime.ubuntu.16.04-x64.runtime.native.System.Security.Cryptography.OpenSsl | 🔗*Transitive* | 4.3.2 |  | ✅Compatible |
| runtime.ubuntu.16.10-x64.runtime.native.System.Security.Cryptography.OpenSsl | 🔗*Transitive* | 4.3.2 |  | ✅Compatible |
| runtime.win-arm64.runtime.native.System.Data.SqlClient.sni | 🔗*Transitive* | 4.4.0 |  | ✅Compatible |
| runtime.win-x64.runtime.native.System.Data.SqlClient.sni | 🔗*Transitive* | 4.4.0 |  | ✅Compatible |
| runtime.win-x86.runtime.native.System.Data.SqlClient.sni | 🔗*Transitive* | 4.4.0 |  | ✅Compatible |
| System.AppContext | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Buffers | 🔗*Transitive* | 4.5.0 |  | ✅Compatible |
| System.Collections | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Collections.Concurrent | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Collections.NonGeneric | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Collections.Specialized | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.ComponentModel | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.ComponentModel.Primitives | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.ComponentModel.TypeConverter | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Console | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Data.SqlClient | 🔗*Transitive* | 4.8.2 | 4.9.1 | Replace with Microsoft.Data.SqlClient: Change namespace; mostly API-compatible; install NuGet package in all projects |
| System.Diagnostics.Debug | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Diagnostics.DiagnosticSource | 🔗*Transitive* | 4.6.0 |  | ✅Compatible |
| System.Diagnostics.Process | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Diagnostics.Tools | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Diagnostics.Tracing | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Dynamic.Runtime | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Globalization | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Globalization.Calendars | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Globalization.Extensions | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.IO | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.IO.Compression | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.IO.Compression.ZipFile | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.IO.FileSystem | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.IO.FileSystem.Primitives | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Linq | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Linq.Expressions | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Memory | 🔗*Transitive* | 4.5.3 |  | ✅Compatible |
| System.Memory.Data | 🔗*Transitive* | 1.0.1 |  | ✅Compatible |
| System.Net.Http | 🔗*Transitive* | 4.3.4 |  | ✅Compatible |
| System.Net.Primitives | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Net.Sockets | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Numerics.Vectors | 🔗*Transitive* | 4.5.0 |  | ✅Compatible |
| System.ObjectModel | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Private.DataContractSerialization | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Reflection | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Reflection.Emit | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Reflection.Emit.ILGeneration | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Reflection.Emit.Lightweight | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Reflection.Extensions | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Reflection.Primitives | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Reflection.TypeExtensions | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Resources.ResourceManager | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Runtime | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Runtime.Extensions | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Runtime.Handles | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Runtime.InteropServices | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Runtime.InteropServices.RuntimeInformation | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Runtime.Numerics | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Runtime.Serialization.Formatters | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Runtime.Serialization.Json | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Runtime.Serialization.Primitives | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Security.AccessControl | 🔗*Transitive* | 4.7.0 |  | ✅Compatible |
| System.Security.Cryptography.Algorithms | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Security.Cryptography.Cng | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Security.Cryptography.Csp | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Security.Cryptography.Encoding | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Security.Cryptography.OpenSsl | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Security.Cryptography.Primitives | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Security.Cryptography.ProtectedData | 🔗*Transitive* | 4.5.0 |  | ✅Compatible |
| System.Security.Cryptography.X509Certificates | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Security.Principal.Windows | 🔗*Transitive* | 4.7.0 |  | ✅Compatible |
| System.Security.SecureString | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Text.Encoding | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Text.Encoding.Extensions | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Text.Json | 🔗*Transitive* | 4.6.0 |  | ✅Compatible |
| System.Text.RegularExpressions | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Threading | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Threading.Tasks | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Threading.Tasks.Extensions | 🔗*Transitive* | 4.5.2 |  | ✅Compatible |
| System.Threading.Thread | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Threading.ThreadPool | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Threading.Timer | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Xml.ReaderWriter | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Xml.XDocument | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Xml.XmlDocument | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Xml.XmlSerializer | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |

