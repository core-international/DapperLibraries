# Plan — `DapperLibrary.Isam` and `DapperLibrary.Excel`

> **Implemented.** 30 `DapperLibrary.Isam.Tests` + 16 `DapperLibrary.Excel.Tests` pass on `net48` and
> `net8.0-windows`; the solution builds in Release and packs both packages (six `lib/` folders and three).
> `DapperLibrary.Tests` has 7 pre-existing failures, the same set before and after this change.
>
> Three deviations from the plan below, each forced by something the code turned out to do:
>
> | Deviation | Why |
> |---|---|
> | `DapperLibrary.Isam` also targets **`net461`** (decision 3 said match the provider exactly) | Without it a net461+ consumer resolves this assembly's `net45` build, compiled against `DapperLibrary.Base`'s `net45` build, while resolving Base's own `net461` build: the two disagree on the identity of `IConfiguration` (CS0012). The provider has no `net461` asset and is consumed there by the usual fallback |
> | `IsamDatabaseModel` clones through a `protected virtual CreateInstance()` rather than assigning in `OnCreatingClone` | The family's pattern assigns the clone then calls `base.OnCreatingClone`. A derived dialect doing the same would have its clone overwritten by a plain `IsamDatabaseModel`, silently downgrading `ExcelDatabaseModel` |
> | `ExcelDatabaseModelTypes` documents **fifteen significant digits**, not 2^53 | A cell is narrower than the double it travels as: `4503599627370496` reads back `4503599627370500` from every column type. Pinned by `AWorkbookNumber_KeepsFifteenSignificantDigits` |
>
> Format limits the tests found and now document: a dBASE `D` field is date-only; a dBASE numeric column reads
> back as `decimal`; a keyless ISAM table cannot have an UPDATE generated for it, so `SaveDataTable` inserts only.


Two new provider projects over the managed `Isam.Data.IsamClient` (dBASE, FoxPro, Text, HTML, Lotus; Excel in its
own package), shaped exactly like [DapperLibrary.Access](Source/DapperLibrary.Access/) — the nearest template,
since both run the same Jet SQL engine.

## Decisions

| # | Decision | Consequence |
|---|---|---|
| 1 | **One** `DapperLibrary.Isam` for the five base formats — format chosen by connection string, as the provider does | One context, one dialect, one README. No per-format contexts; `Extended Properties`/`Format` is the consumer's knob |
| 2 | Excel in a **separate `DapperLibrary.Excel`** (not `.Isam.Excel`) | Its own package and TFMs, so NPOI never reaches a base consumer; it carries the Excel-specific dialect |
| 3 | `DapperLibrary.Isam` TFMs **match the provider exactly**: `net35;net40;net45;netstandard2.0;netstandard2.1` | No `net461` (the family's usual target) — nothing resolves by fallback |
| 4 | `Net4x` prefix (`Net4s` read as a typo) | `PackageId` stays derived: `Net4x.$(MSBuildProjectName)` |

## Blocking verification — all checked, nothing outstanding

| Check | Result |
|---|---|
| `Isam.Data.IsamClient.Base` in the shared feed `D:\Starb\Packages` | ✔ `1.0.0.26271`, `lib/{net35,net40,net45,netstandard2.0,netstandard2.1}` |
| `Isam.Data.IsamClient.Excel` in the feed | ✔ `1.0.0.26271`, `lib/{net472,netstandard2.0,netstandard2.1}`, deps `Isam.Data.IsamClient.Base` + `NPOI 2.8.1` |
| Package id ≠ assembly name | ✔ `Isam.Data.IsamClient.Base` ships `Isam.Data.IsamClient.dll`; the namespace, and so `ProviderTypeNamespace`, is `Isam.Data.IsamClient` |
| The ADO.NET surface the family needs | ✔ `IsamClientFactory.Instance`, `IsamConnection`, `IsamCommand`, `IsamCommandBuilder`, `IsamDataAdapter`, `IsamRowUpdating/UpdatedEventArgs`, `IsamDbType`, `IsamTransaction` |
| DDL type vocabulary is one shared map, not per format | ✔ `Jet.Data.SqlEngine/Sql/Binding/DataTypeMap.cs:17-140` — `TEXT(n)`, `LONGTEXT`, `BYTE`, `SMALLINT`, `INTEGER`, `BIGINT`, `REAL`, `DOUBLE`, `CURRENCY`, `DATETIME`, `BIT`, `GUID`, `BINARY(n)`, `LONGBINARY`, `DECIMAL(p,s)` |
| Excel format needs no wiring from us | ✔ the base loads it by name — `Isam.Data.IsamClient/Internal/Catalog/FormatRegistry.cs:25`; `ExcelFormatRegistration.Register()` is the explicit equivalent |
| `net472` consuming a `net45` project reference | ✔ precedent inside the provider repo: `Isam.Data.IsamClient.Excel`'s `net472` references the base's `net45` |
| `NuGetAudit` opt-out | ✔ central, keyed on the TFM list — [Directory.Build.targets:42](Directory.Build.targets#L42). Nothing per project |

One item to settle **while writing** `ExcelDatabaseModelTypes`, not before:
`Isam.Data.IsamClient.Excel/ExcelValues.cs:29-44` handles `Text, Memo, Boolean, DateTime, ExtDateTime, Double,
Numeric, Money, Int32` — **no `BigInt`**. Confirm a `BIGINT` column is refused on `CREATE TABLE`, then map
`Int64` to `DECIMAL(19,0)` (exact, `Numeric` is supported) rather than Access's `BIGINT`.

## 1. `Source/DapperLibrary.Isam/` → `Net4x.DapperLibrary.Isam`

| File | From |
|---|---|
| `DapperLibrary.Isam.csproj` | [DapperLibrary.Paradox.csproj](Source/DapperLibrary.Paradox/DapperLibrary.Paradox.csproj) — swap the package reference, drop every `net461` line (the TFM list and the four `net461` conditions) |
| `Directory.Build.Props`, `Directory.Build.Targets` | verbatim copies of [Paradox's](Source/DapperLibrary.Paradox/Directory.Build.Props) |
| `IsamProviderFactory.cs` | [ParadoxProviderFactory.cs](Source/DapperLibrary.Paradox/ParadoxProviderFactory.cs), names swapped |
| `DbContexts/IsamDapperContext.cs` | [ParadoxDapperContext.cs](Source/DapperLibrary.Paradox/DbContexts/ParadoxDapperContext.cs), names swapped |
| `DbContexts/IsamDatabaseModel.cs` | new — below |
| `DbContexts/IsamDatabaseModelTypes.cs` | new — below |
| `DbContexts/IsamDatabaseEnumTypes.cs` | new — below |
| `Extensions/IsamConnectionExtension.cs` | [AccessConnectionExtension.cs](Source/DapperLibrary.Access/Extensions/AccessConnectionExtension.cs), names swapped |
| `README.md` | new, modelled on [Access's](Source/DapperLibrary.Access/README.md); packed through `PackageReadmeFile` |

### csproj — the parts that differ from Paradox's

```xml
<TargetFrameworks>net35;net40;net45;netstandard2.0;netstandard2.1</TargetFrameworks>
...
<PackageReference Include="Isam.Data.IsamClient.Base" Version="$(IsamDataIsamClientVersion).$(VersionBuildSuffix)" />
<PackageReference Include="Net4x.NuGetUtility" PrivateAssets="All" Version="$(NuGetUtilityVersion)" />
<PackageReference Include="System.Configuration.ConfigurationManager" Condition="'$(TargetFramework)' == 'netstandard2.0'" Version="$(SystemConfigurationConfigurationManager9Version)" />
<PackageReference Include="System.Configuration.ConfigurationManager" Condition="'$(TargetFramework)' == 'netstandard2.1'" Version="$(SystemConfigurationConfigurationManager9Version)" />
...
<InternalsVisibleTo Include="DapperLibrary.Isam.Tests" Key="0024000004800000...bff56d0bbf0" />  <!-- the repo public key, as in Paradox's -->
```

The legacy `Reference` items (`System`, `System.Configuration` with `Aliases="ms"`, `System.Core`, `System.Data`,
`System.Data.DataSetExtensions`, `System.Linq`, `System.Xml`) are copied for `net35`/`net40`/`net45` only.

### `IsamDatabaseModel`

Jet SQL, so this is `AccessDatabaseModel` verbatim except the clone type. The `[` `]` delimiters, `@` prefix,
`#…#` date literal, 255-character Text limit and absent identity expression are the engine's, not Access's.

```csharp
public class IsamDatabaseModel : DatabaseModel
{
    public override string BeginDelimiter { get; } = "[";
    public override string EndDelimiter { get; } = "]";
    public override string EndOfStatement { get; } = ";";
    public override string ParameterPrefix { get; } = "@";
    public override string ParameterName { get; } = "Par";

    /// <summary>The widest Text column the Jet engine accepts; past it a column is a Memo.</summary>
    public override string Max { get; } = "255";

    /// <summary>
    /// No ISAM has an identity expression a SELECT can project: only FoxPro has an auto-incrementing
    /// field, and that is a column type (<c>COUNTER</c>), not a modifier or a function.
    /// </summary>
    public override string? IdentityInitializer { get; set; } = null;

    /// <summary>Jet SQL writes date/time literals between <c>#</c> signs.</summary>
    public override Func<DateTime, string>? FormatDatetimeAsString { get; set; } =
        d => $"#{d:yyyy-MM-dd HH:mm:ss}#";

    public override IDatabaseModelTypes Types { get; } = new IsamDatabaseModelTypes();
    public override IDatabaseEnumTypes EnumTypes { get; } = new IsamDatabaseEnumTypes();

    protected override void OnCreatingClone(ValueEventArgs<IDatabaseModel> valueEventArgs)
    {
        valueEventArgs.Value = new IsamDatabaseModel();
        base.OnCreatingClone(valueEventArgs);
    }
}
```

### `IsamDatabaseModelTypes`

Every name below is one the shared DDL map accepts. The `<remarks>` records what the *file* then does with it —
the part that is not Access.

```csharp
/// <remarks>
/// The type names are the Jet engine's; what a file can hold is the format's. dBASE and FoxPro have one
/// numeric field type, so BYTE/SMALLINT/INTEGER/BIGINT all land in an <c>N</c> field wide enough for their
/// range and read back as a Long; GUID becomes a 36-character <c>C</c> field; a dBASE table refuses
/// Date/Time Extended. Unsigned 32/64-bit values go to an exact DECIMAL because Jet integers are signed.
/// </remarks>
public class IsamDatabaseModelTypes : DatabaseModelTypes
{
    public override string Int64 { get; } = "BIGINT";
    public override string Int32 { get; } = "INTEGER";
    public override string Int16 { get; } = "SMALLINT";
    public override string Bool { get; } = "BIT";
    public override string Guid { get; } = "GUID";
    public override string Variant { get; } = "LONGBINARY";
    public override string DateTime { get; } = "DATETIME";
    public override string DateTimeOffset { get; } = "DATETIME";
    public override string Char { get; } = "CHAR({0})";
    public override string Text { get; } = "LONGTEXT";
    public override string Binary { get; } = "BINARY({0})";
    public override string VarBinary { get; } = "LONGBINARY";
    public override string Image { get; } = "LONGBINARY";
    public override string Decimal { get; } = "DECIMAL";
    public override string Single { get; } = "REAL";
    public override string VarChar { get; } = "VARCHAR({0})";
    public override string Double { get; } = "DOUBLE";
    public override string Byte { get; } = "BYTE";
    public override string UInt16 { get; } = "INTEGER";
    public override string UInt32 { get; } = "DECIMAL(10,0)";
    public override string UInt64 { get; } = "DECIMAL(20,0)";
    public override string SByte { get; } = "SMALLINT";
}
```

### `IsamDatabaseEnumTypes`

`IsamDbType` values *are* the engine's `JetColumnType` codes, so the map is Access's with `IsamDbType` names.

```csharp
public class IsamDatabaseEnumTypes : DatabaseEnumTypes
{
    public override Enum? Bool { get; } = IsamDbType.Boolean;
    public override Enum? DateTime { get; } = IsamDbType.DateTime;
    public override Enum? DateTimeOffset { get; } = IsamDbType.DateTime;
    public override Enum? Char { get; } = IsamDbType.Text;
    public override Enum? VarChar { get; } = IsamDbType.Text;
    public override Enum? Text { get; } = IsamDbType.Memo;
    public override Enum? Binary { get; } = IsamDbType.Binary;
    public override Enum? VarBinary { get; } = IsamDbType.OleObject;
    public override Enum? Image { get; } = IsamDbType.OleObject;
    public override Enum? Decimal { get; } = IsamDbType.Decimal;
    public override Enum? Single { get; } = IsamDbType.Single;
    public override Enum? Double { get; } = IsamDbType.Double;
    public override Enum? Byte { get; } = IsamDbType.Byte;
    public override Enum? UInt16 { get; } = IsamDbType.Long;
    public override Enum? UInt32 { get; } = IsamDbType.Decimal;
    public override Enum? UInt64 { get; } = IsamDbType.Decimal;
    public override Enum? Int64 { get; } = IsamDbType.BigInt;
    public override Enum? Int32 { get; } = IsamDbType.Long;
    public override Enum? SByte { get; } = IsamDbType.Short;
    public override Enum? Int16 { get; } = IsamDbType.Short;
    public override Enum? Guid { get; } = IsamDbType.Guid;
    public override Enum? Variant { get; } = null;
}
```

## 2. `Source/DapperLibrary.Excel/` → `Net4x.DapperLibrary.Excel`

TFMs `net472;netstandard2.0;netstandard2.1` — NPOI's set, and so the Excel package's. No legacy `Reference`
items, no `net461`.

```xml
<TargetFrameworks>net472;netstandard2.0;netstandard2.1</TargetFrameworks>
...
<PackageReference Include="Isam.Data.IsamClient.Excel" Version="$(IsamDataIsamClientExcelVersion).$(VersionBuildSuffix)" />
...
<ProjectReference Include="..\DapperLibrary.Isam\DapperLibrary.Isam.csproj" />
<ProjectReference Include="..\DapperLibrary\DapperLibrary.Base.csproj" />
```

| File | Holds |
|---|---|
| `ExcelProviderFactory.cs` | `: IsamProviderFactory`, overriding only `CreateDatabaseModel` → `ExcelDatabaseModel`. The adapter, the client factory and the row events stay the base's |
| `DbContexts/ExcelDapperContext.cs` | `: DapperContext`, a copy of `IsamDapperContext` passing `new ExcelProviderFactory()`. Its static constructor calls `ExcelFormatRegistration.Register()` — the provider finds the format by name anyway, so this only makes it explicit and trimming-safe |
| `DbContexts/ExcelDatabaseModel.cs` | `: IsamDatabaseModel`, overriding `Types` and `OnCreatingClone` |
| `DbContexts/ExcelDatabaseModelTypes.cs` | `: IsamDatabaseModelTypes` — `Int64` → `DECIMAL(19,0)` (see the blocking note); a worksheet cell has no binary type, so `Binary`/`VarBinary`/`Image`/`Variant` are documented as unusable |
| `Extensions/ExcelConnectionExtension.cs` | `ToExcelDapperContext(this IsamConnection, bool ownsConnection = false)` |
| `README.md` | new; states that a sheet with formulas or merged cells is read-only and that Excel has no date before 1900 |

The connection type is `IsamConnection` for both packages, so this extension method is deliberately **not**
called `ToDapperContext`: same name, same receiver, two namespaces would be ambiguous wherever both are imported.

## 3. Edits to shared files

| File | Edit |
|---|---|
| [Directory.NuGet.props:15](Directory.NuGet.props#L15) | after `DapperLibraryVersion`, keeping the list alphabetical: `<IsamDataIsamClientExcelVersion>1.0.0</IsamDataIsamClientExcelVersion>` and `<IsamDataIsamClientVersion>1.0.0</IsamDataIsamClientVersion>` |
| [DapperLibrary.Base.csproj:61](Source/DapperLibrary/DapperLibrary.Base.csproj#L61) | four more `InternalsVisibleTo` `AssemblyAttribute` blocks after the `DapperLibrary.Paradox.Tests` one — `DapperLibrary.Isam`, `DapperLibrary.Isam.Tests`, `DapperLibrary.Excel`, `DapperLibrary.Excel.Tests`, each with the repo public key. **Omitting one fails with unrelated-looking accessibility errors** |
| [DapperLibraries.sln:76](DapperLibraries.sln#L76) | four `Project(…)` lines with fresh GUIDs, after the `DapperLibrary.Access.Tests` entry |
| [DapperLibraries.sln:220](DapperLibraries.sln#L220) | 16 `ProjectConfigurationPlatforms` lines (Debug/Release × ActiveCfg/Build.0) |
| [DapperLibraries.sln:294](DapperLibraries.sln#L294) | four `NestedProjects` lines — sources under `{82115E0C-FE41-4989-BDDB-01F9A034FC18}`, tests under `{041B9BE4-F117-42AB-8E28-782FD5B3911D}` |

Nothing else in the family changes: no server, no Docker container, no `Installation` detection.

## 4. Tests

`Tests/DapperLibrary.Isam.Tests/` and `Tests/DapperLibrary.Excel.Tests/`, both `net48;net8.0-windows`, mirroring
[DapperLibrary.Paradox.Tests](Tests/DapperLibrary.Paradox.Tests/) file for file. Neither needs anything installed —
temp files only, as Paradox and Access do.

| File | Content |
|---|---|
| `AssemblyTestCollectionBehavior.cs` | verbatim [copy](Tests/DapperLibrary.Access.Tests/AssemblyTestCollectionBehavior.cs) — `Use()` swaps a process-wide creator |
| `DbaseDirectory.cs` | after [ParadoxDirectory.cs](Tests/DapperLibrary.Paradox.Tests/ParadoxDirectory.cs): temp directory, `Data Source=…;Extended Properties="dBASE IV;"` |
| `IsamProviderTests.cs` | after [AccessProviderTests.cs](Tests/DapperLibrary.Access.Tests/AccessProviderTests.cs): the factory wraps `IsamClientFactory.Instance` and creates `IsamConnection`/`IsamDataAdapter`/`IsamDatabaseModel`, `ProviderTypeNamespace == "Isam.Data.IsamClient"`; adapter row events; dialect asserts (`[Order Lines]`, `#…#`, `Max`, null `IdentityInitializer`, `Clone()` type); enum-type asserts; `Use()`/`UseOnce()` |
| `IsamDapperContextTests.cs` | CRUD through `context.Operations` and `context["Other"]`, the schema indexers, a `DECIMAL(p,s)` and a `DATETIME` round-trip — where a file format can drift from a server |
| `ConnectionToDapperContextTests.cs` | the cast and `ToDapperContext(true/false)` ownership, after [Paradox's](Tests/DapperLibrary.Paradox.Tests/ConnectionToDapperContextTests.cs) |
| `TextDirectory.cs`, `HtmlFile.cs`, `LotusDirectory.cs` | one round-trip apiece, so the single dialect is pinned against more than dBASE |
| Excel suite | `WorkbookFile.cs` (a temp `.xlsx`, `Extended Properties="Excel 12.0 Xml;HDR=YES;"`), `ExcelProviderTests.cs`, `ExcelDapperContextTests.cs` |

## 5. Verification

```powershell
# one at a time - concurrent restores corrupt project.assets.json
& "C:\Program Files\Microsoft Visual Studio\18\Enterprise\MSBuild\Current\Bin\MSBuild.exe" DapperLibraries.sln -t:restore -p:RestorePackagesConfig=true
& "C:\Program Files\Microsoft Visual Studio\18\Enterprise\MSBuild\Current\Bin\MSBuild.exe" DapperLibraries.sln -m /property:Configuration=Release
dotnet test Tests\DapperLibrary.Isam.Tests\DapperLibrary.Isam.Tests.csproj -f net8.0-windows
dotnet test Tests\DapperLibrary.Excel.Tests\DapperLibrary.Excel.Tests.csproj -f net8.0-windows
dotnet test Tests\DapperLibrary.Tests\DapperLibrary.Tests.csproj -f net8.0-windows          # nothing shared regressed
```

Then confirm `Packages\Net4x.DapperLibrary.Isam.*.nupkg` carries five `lib/` folders and
`Net4x.DapperLibrary.Excel.*.nupkg` three, and that the Excel package depends on `Net4x.DapperLibrary.Isam`
plus `Isam.Data.IsamClient.Excel`.

## 6. Risks

| Risk | Mitigation |
|---|---|
| `DapperLibrary.Excel`'s `net472` resolves `DapperLibrary.Isam`'s `net45` by fallback | Intended, and what the provider repo already does. If it ever warns, add `net472` to `DapperLibrary.Isam` rather than dropping a TFM |
| The Excel project is **audited** — `net472` does not match the legacy opt-out at [Directory.Build.targets:42](Directory.Build.targets#L42) — so an NPOI advisory would surface | A warning, not an error. Leave it visible; do not widen the opt-out |
| One dialect, six formats: a type the model emits may be refused by a given file (`BIGINT` in Excel, Date/Time Extended in dBASE) | Documented per format in the READMEs and in `IsamDatabaseModelTypes`'s `<remarks>`; the provider refuses rather than approximates, so a test catches it |
| A sibling-repo repack on the same day keeps its version number | Build `Isam.Data.IsamClient` in Release first, then delete that version's folder from `~/.nuget/packages` before restoring here |
| dBASE `DELETE` only flags the record; HTML and Lotus rewrite the whole document | A file-format property, not ours. Stated in the README; tests assert on what a re-read returns, never on file bytes |
