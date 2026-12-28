# C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Aggregation.Cache\Czf.Radiocom.Aggregation.Cache.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net6.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 2
- **Dependants**: 1
- **Number of Files**: 5
- **Number of Files with Incidents**: 1
- **Lines of Code**: 574
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

## Related Projects

**Depends on (2)** — projects this one references:

- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Aggregation.Contracts\Czf.Radiocom.Aggregation.Contracts.csproj](../projects/Czf.Radiocom.Aggregation.Contracts.md)
- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Aggregation.Entities\Czf.Radiocom.Aggregation.Entities.csproj](../projects/Czf.Radiocom.Aggregation.Entities.md)

**Depended on by (1)** — projects that reference this one:

- [C:\dev\solutions\RadiocomDataAggregationEngine\Czf.Radiocom.Aggregation.App\Czf.Radiocom.Aggregation.App.csproj](../projects/Czf.Radiocom.Aggregation.App.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (1)"]
        P1["<b>📦&nbsp;Czf.Radiocom.Aggregation.App.csproj</b><br/><small>net6.0</small>"]
        click P1 "../projects/Czf.Radiocom.Aggregation.App.md"
    end
    subgraph current["Czf.Radiocom.Aggregation.Cache.csproj"]
        MAIN["<b>📦&nbsp;Czf.Radiocom.Aggregation.Cache.csproj</b><br/><small>net6.0</small>"]
        click MAIN "../projects/Czf.Radiocom.Aggregation.Cache.md"
    end
    subgraph downstream["Dependencies (2)"]
        P5["<b>📦&nbsp;Czf.Radiocom.Aggregation.Contracts.csproj</b><br/><small>net6.0</small>"]
        P6["<b>📦&nbsp;Czf.Radiocom.Aggregation.Entities.csproj</b><br/><small>net6.0</small>"]
        click P5 "../projects/Czf.Radiocom.Aggregation.Contracts.md"
        click P6 "../projects/Czf.Radiocom.Aggregation.Entities.md"
    end
    P1 --> MAIN
    MAIN --> P5
    MAIN --> P6

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 509 |  |
| ***Total APIs Analyzed*** | ***509*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| Microsoft.Azure.Cosmos.Table | 1.0.8 | — | 🔵 Optional | NuGet package is deprecated |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

## Project Package References

| Package | Type | Current Version | Suggested Version | Description |
| :--- | :---: | :---: | :---: | :--- |
| Microsoft.Azure.Cosmos.Table | Explicit | 1.0.8 |  | ⚠️NuGet package is deprecated |
| Microsoft.Azure.DocumentDB.Core | 🔗*Transitive* | 2.11.2 |  | ✅Compatible |
| Microsoft.CSharp | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| Microsoft.NETCore.Platforms | 🔗*Transitive* | 1.1.1 |  | ✅Compatible |
| Microsoft.NETCore.Targets | 🔗*Transitive* | 1.1.0 |  | ✅Compatible |
| Microsoft.OData.Core | 🔗*Transitive* | 7.6.4 |  | ✅Compatible |
| Microsoft.OData.Edm | 🔗*Transitive* | 7.6.4 |  | ✅Compatible |
| Microsoft.Spatial | 🔗*Transitive* | 7.6.4 |  | ✅Compatible |
| Microsoft.Win32.Primitives | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| NETStandard.Library | 🔗*Transitive* | 1.6.1 |  | ✅Compatible |
| Newtonsoft.Json | 🔗*Transitive* | 10.0.2 |  | ✅Compatible |
| runtime.debian.8-x64.runtime.native.System.Security.Cryptography.OpenSsl | 🔗*Transitive* | 4.3.2 |  | ✅Compatible |
| runtime.fedora.23-x64.runtime.native.System.Security.Cryptography.OpenSsl | 🔗*Transitive* | 4.3.2 |  | ✅Compatible |
| runtime.fedora.24-x64.runtime.native.System.Security.Cryptography.OpenSsl | 🔗*Transitive* | 4.3.2 |  | ✅Compatible |
| runtime.native.System | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| runtime.native.System.IO.Compression | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| runtime.native.System.Net.Http | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| runtime.native.System.Net.Security | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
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
| System.AppContext | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Buffers | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Collections | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Collections.Concurrent | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Collections.Immutable | 🔗*Transitive* | 1.3.0 |  | ✅Compatible |
| System.Collections.NonGeneric | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Collections.Specialized | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.ComponentModel | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.ComponentModel.Primitives | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.ComponentModel.TypeConverter | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Console | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Diagnostics.Debug | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Diagnostics.DiagnosticSource | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Diagnostics.Tools | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Diagnostics.TraceSource | 🔗*Transitive* | 4.0.0 |  | ✅Compatible |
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
| System.Linq.Queryable | 🔗*Transitive* | 4.0.1 |  | ✅Compatible |
| System.Net.Http | 🔗*Transitive* | 4.3.4 |  | ✅Compatible |
| System.Net.NameResolution | 🔗*Transitive* | 4.0.0 |  | ✅Compatible |
| System.Net.NetworkInformation | 🔗*Transitive* | 4.1.0 |  | ✅Compatible |
| System.Net.Primitives | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Net.Requests | 🔗*Transitive* | 4.0.11 |  | ✅Compatible |
| System.Net.Security | 🔗*Transitive* | 4.3.2 |  | ✅Compatible |
| System.Net.Sockets | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Net.WebHeaderCollection | 🔗*Transitive* | 4.0.1 |  | ✅Compatible |
| System.ObjectModel | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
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
| System.Runtime.Serialization.Primitives | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Security.Claims | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Security.Cryptography.Algorithms | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Security.Cryptography.Cng | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Security.Cryptography.Csp | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Security.Cryptography.Encoding | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Security.Cryptography.OpenSsl | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Security.Cryptography.Primitives | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Security.Cryptography.X509Certificates | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Security.Principal | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Security.Principal.Windows | 🔗*Transitive* | 4.0.0 |  | ✅Compatible |
| System.Security.SecureString | 🔗*Transitive* | 4.0.0 |  | ✅Compatible |
| System.Text.Encoding | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Text.Encoding.Extensions | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Text.RegularExpressions | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Threading | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Threading.Overlapped | 🔗*Transitive* | 4.0.1 |  | ✅Compatible |
| System.Threading.Tasks | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Threading.Tasks.Extensions | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Threading.Thread | 🔗*Transitive* | 4.0.0 |  | ✅Compatible |
| System.Threading.ThreadPool | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Threading.Timer | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Xml.ReaderWriter | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Xml.XDocument | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |
| System.Xml.XmlDocument | 🔗*Transitive* | 4.3.0 |  | ✅Compatible |

