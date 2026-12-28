# C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Shared.Contracts\Czf.Radiocom.Shared.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net6.0
- **Proposed Target Framework:** net10.0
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
        P3["<b>📦&nbsp;Czf.Radiocom.Repository.csproj</b><br/><small>net6.0</small>"]
        P8["<b>📦&nbsp;Czf.Radiocom.Event.Repository.csproj</b><br/><small>net6.0</small>"]
        click P3 "../projects/Czf.Radiocom.Repository.md"
        click P8 "../projects/Czf.Radiocom.Event.Repository.md"
    end
    subgraph current["Czf.Radiocom.Shared.csproj"]
        MAIN["<b>📦&nbsp;Czf.Radiocom.Shared.csproj</b><br/><small>net6.0</small>"]
        click MAIN "../projects/Czf.Radiocom.Shared.md"
    end
    P3 --> MAIN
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
| Microsoft.Extensions.Options | 3.1.13 | 10.0.16 | 🟡 Potential | NuGet package upgrade is recommended |
| System.Data.SqlClient | 4.8.2 | 4.9.1 | 🔵 Optional | NuGet package contains security vulnerability |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

## Project Package References

| Package | Type | Current Version | Suggested Version | Description |
| :--- | :---: | :---: | :---: | :--- |
| Microsoft.Azure.Services.AppAuthentication | Explicit | 1.6.0 |  | ✅Compatible |
| Microsoft.CSharp | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| Microsoft.Extensions.DependencyInjection.Abstractions | 🔗*Transitive* | 3.1.13 |  | ✅Compatible |
| Microsoft.Extensions.Options | Explicit | 3.1.13 | 10.0.16 | NuGet package upgrade is recommended |
| Microsoft.Extensions.Primitives | 🔗*Transitive* | 3.1.13 |  | ✅Compatible |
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
| System.Buffers | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Collections | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Collections.Concurrent | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Collections.NonGeneric | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Collections.Specialized | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.ComponentModel | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.ComponentModel.Primitives | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.ComponentModel.TypeConverter | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Console | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Data.SqlClient | Explicit | 4.8.2 | 4.9.1 | Replace with Microsoft.Data.SqlClient: Change namespace; mostly API-compatible; install NuGet package in all projects |
| System.Diagnostics.Debug | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Diagnostics.DiagnosticSource | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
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
| System.Net.Http | 🔗*Transitive* | 4.3.4 |  | ✅Compatible |
| System.Net.Primitives | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Net.Sockets | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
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
| System.Security.Cryptography.X509Certificates | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Security.Principal.Windows | 🔗*Transitive* | 4.7.0 |  | ✅Compatible |
| System.Security.SecureString | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Text.Encoding | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Text.Encoding.Extensions | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Text.RegularExpressions | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Threading | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Threading.Tasks | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Threading.Tasks.Extensions | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Threading.Thread | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Threading.ThreadPool | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Threading.Timer | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Xml.ReaderWriter | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Xml.XDocument | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Xml.XmlDocument | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Xml.XmlSerializer | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |

