# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this repository is

`DapperLibraries.sln` is a multi-project .NET solution (~45 projects) that produces a family of NuGet packages published under the `Net4x.*` prefix. The centrepiece is **DapperLibrary**: an engine-agnostic data-access layer over ADO.NET + Dapper, built around `DapperContext` / `IDapperContext`. Several unrelated support libraries (spreadsheets, DI, Serilog, property bags, REST client) live in the same solution because they share the same build/packaging infrastructure.

The defining constraint of this codebase is **extreme multi-targeting**: core libraries build for `net35;net40;net45;net461;netstandard2.0;netstandard2.1`. Almost every design decision (conditional compilation, the `Net4x.*` polyfill dependencies, hand-rolled async bridges) follows from that.

## Build and test

There is no `global.json`. Builds are done locally with MSBuild from a Visual Studio developer prompt — `dotnet build` alone will not handle the `net35`/`net40` targets. CI runs [.github/workflows/build.yml](.github/workflows/build.yml) on Windows.

```powershell
Build.bat                 # clean + restore + build, stops on first failure, does not push
Test.bat                  # test suites that need no external database
Publish.bat "message" 42  # build + test + pack + commit + push, pinning VersionBuildSuffix=42

# Equivalent by hand
MSBuild.exe DapperLibraries.sln -t:restore -p:RestorePackagesConfig=true
MSBuild.exe DapperLibraries.sln -m /property:Configuration=Release

# Single project
MSBuild.exe DapperLibrary\DapperLibrary.Base.csproj /property:Configuration=Debug
```

Restore is slow (several minutes) because the `Net4x.*` references float — see Versioning below. **Never run two restores concurrently**; a `dotnet` restore racing an MSBuild restore corrupts `obj/project.assets.json` and produces `NETSDK1005 … doesn't have a target for 'netstandard2.1'`. The fix is a clean full-solution restore.

Tests are xUnit (`Net4x.XunitTests` + `Microsoft.NET.Test.Sdk`, `NSubstitute` for mocking). The VSTest adapter is injected for every `IsTestProject` from [Directory.Build.targets](Directory.Build.targets) — without it `dotnet test` reports "No test is available".

```powershell
dotnet test DapperLibrary.Tests\DapperLibrary.Tests.csproj
dotnet test DapperLibrary.Tests\DapperLibrary.Tests.csproj -f net8.0-windows   # pick one TFM
dotnet test DapperLibrary.Tests\DapperLibrary.Tests.csproj --filter "FullyQualifiedName~DapperContextTests"
dotnet test DapperLibrary.Tests\DapperLibrary.Tests.csproj --filter "FullyQualifiedName~DapperContextTests.BeginTransaction_Commits_Successfully"
```

Tests that mutate the `DapperContextFactory.Instance` singleton must be in `[Collection("Non-Parallel Collection")]` (see [NonParallelCollectionDefinitionClass.cs](DapperLibrary.Tests/NonParallelCollectionDefinitionClass.cs)) — the factory is process-wide static state and parallel tests corrupt each other.

Test projects have external prerequisites: `DapperLibrary.SqlServer.Tests` needs LocalDB (or Docker), `DapperLibrary.Docker.Tests` needs a running Docker daemon (Testcontainers).

## Versioning and packaging

- **Packing only happens in Release.** `GeneratePackageOnBuild` is conditioned on `Configuration=Release` in [Directory.Build.props](Directory.Build.props); a Debug build no longer writes `.nupkg` files into `Packages\` (a symlink to `/d/Starb/Packages`, also registered as a local NuGet feed in [Nuget.Config](Nuget.Config)). Override with `-p:GeneratePackageOnBuild=true` when a local Debug package is genuinely wanted.
- `PackageId` is `Net4x.$(MSBuildProjectName)`; version is `$(DapperLibraryVersion).$(VersionSuffix)` — `DapperLibraryVersion` lives in [Directory.Nuget.Props](Directory.Nuget.Props), `VersionSuffix` in [Directory.Build.props](Directory.Build.props).
- [Directory.Nuget.Props](Directory.Nuget.Props) is a ~19k-line property bag of `<XxxVersion>` variables shared across the author's repositories — **not** Central Package Management. `.csproj` files reference packages as `Version="$(SomethingVersion).$(VersionBuildSuffix)"`. `VersionBuildSuffix` defaults to `*`, so sibling `Net4x.*` packages float to the latest local build; **pin it for releases** with `-p:VersionBuildSuffix=<n>` (what `Publish.bat` does with its second argument). Opt into lock files with `-p:UseLockFiles=true`.
- `NuGetAudit` is on except for `net35`/`net40`/`net45`, where the advisory noise is unactionable.
- `UploadPackages.bat` pushes from `Packages\` using `%ApiKey%`. Do not run it unless asked.
- All assemblies are strong-named with `SignKey.snk`.

## Architecture

### Core: `DapperLibrary` (project dir `DapperLibrary/`, project file `DapperLibrary.Base.csproj`, root namespace `DapperLibrary`)

`DapperContext` is a partial class split across [DbContexts/DapperContext.cs](DapperLibrary/DbContexts/DapperContext.cs), `.Cache.cs`, `.Internals.cs`, `.Operations.cs`. It is a **thin facade**: it owns connection lifetime, connection-string resolution and the provider factory, and delegates everything else.

Two parallel operation surfaces exist, and this duplication is deliberate:

| Surface | Entry point | Implementation |
| --- | --- | --- |
| Default connection | `context.Operations.Xxx(...)` | `Internals/DbContexts/DefaultConnection/Operations.*.cs` |
| Named connection | `context["OtherDb"].Xxx(...)` → `ICustomConnection` | `Internals/DbContexts/CustomConnection/ConnectionOperations.*.cs` |

Both are split one-file-per-operation (`Operations.Query.cs`, `Operations.SaveDataTable.cs`, …) and mirrored by one interface file per operation under `Interfaces/DbContexts/Operations/`. When you add an operation you generally touch four files: the interface, the interface's `.DefaultConnection` counterpart, and both implementations. Follow the existing file-per-operation split rather than appending to a big file.

Other core pieces:

- **`DapperContextFactory.Instance`** ([Factory/DapperContextFactory.cs](DapperLibrary/Factory/DapperContextFactory.cs)) is a static singleton exposing `IDapperContextFactory`. Internal members are reached via the cast `((DapperContextFactoryInternal)DapperContextFactory.Instance)` — this idiom appears throughout the codebase and in tests. It holds global mutable defaults (`DefaultConnectionString`, `DefaultConnectionStringToRead`) and the live `DapperContexts` list.
- **`ParameterModel`** ([Internals/Model/ParameterModel.cs](DapperLibrary/Internals/Model/ParameterModel.cs)) translates positional placeholders in SQL into provider-native named parameters: `SELECT {0:out}, F1 FROM T WHERE K = {1}` → `SELECT @Par0, F1 FROM T WHERE K = @Par1`. `:out` marks output parameters, whose values are copied back after execution. Providers vary the prefix (`@`, `:`, `?`) via `IProviderFactory.ParameterModel`.
- **`Schema`** — `context.Schema` returns a fresh `DatabaseSchema`; each metadata kind is its own indexer class in [DbContexts/Schema/](DapperLibrary/DbContexts/Schema/) (`ColumnNames["Orders"]`, `ColumnType["Orders","Date"]`, `IdentityColumnIndex[...]`). Reads go through `CacheUtility` keyed on `{connectionString}_{table}_{kind}`; DDL paths call `CleanCacheForTable` to invalidate.
- **Connection lifetime** — connections are tracked per connection-string name in `Behavior.Connections`. Executing while a `DbDataReader` is open on a connection allocates a *new* connection rather than disturbing the reader. `CloseConnection` (`AsSoonAsPossible` / `WhenDataReaderCloses` / `AtDispose`) maps onto `CommandBehavior` + `Behavior.KeepOpen`.
- **Entity mapping** — attributes in [Attributes/](DapperLibrary/Attributes/): `TableNameAttribute`, `ColumnNameAttribute`, `PrimaryKeyAttribute(position)`, `TimestampAttribute`, consumed by `DatabaseModel` / `ParameterModel`.

### Provider projects

Each engine (`SqlServer`, `SQLite`, `MySql`, `Postgres`, `Oracle`, `Firebird`, `Odbc`, `OleDb`, `Generic`, `Mock`) follows an identical five-type shape:

```
XxxDapperContext      : DapperContext          // + static Use() / UseOnce() registration helpers
XxxProviderFactory    : ProviderFactoryBase    // wraps the ADO.NET DbProviderFactory
XxxDatabaseModel      : IDatabaseModel         // SQL dialect: identity syntax, datetime literals
XxxDatabaseModelTypes / XxxDatabaseEnumTypes   // CLR ↔ DB type maps
```

[DapperLibrary.SqlServer/DbContexts/SqlDapperContext.cs](DapperLibrary.SqlServer/DbContexts/SqlDapperContext.cs) is the reference implementation — copy its `Use()`/`UseOnce()`/`ContextCreated` wiring when adding an engine. `UseOnce()` differs from `Use()` only by attaching a `Disposed` handler that unregisters the context creator.

### Satellite projects

- `DapperLibrary.Extensions.Base` — extension methods over `IDapperContext` / `DataTable` / `IDataReader`. Note the pervasive `Xxx.cs` + `Xxx.DefaultConnection.cs` file pairing: the first takes an explicit connection-string name, the second is the overload that uses the context default.
- `DapperLibrary.StatementBuilder` — CREATE/SELECT/WHERE/MERGE generation from `DataTable`/`DbDataReader` metadata.
- `DapperLibrary.MergeUtility` — upsert engine (`MergeDataTable`) built on top of StatementBuilder.
- `DapperLibrary.Archive` — prefix-based archive-table workflow.
- `DapperLibrary.Pivot` — in-memory `DataTable` pivoting.
- **Test-support stack**, layered: `InMemory` (SQLite in-memory, inherits `SQLiteDapperContext`) → `Mock` (fake ADO.NET provider, no DB at all) → `MockSqlServer` (LocalDB `.mdf`, optional Testcontainers) → `Docker` (Testcontainers wrappers for SQL Server/Postgres/MySQL/Oracle/Firebird) → `Installation` (MSI/Docker presence detection).
- Non-Dapper libraries sharing the solution: `DependencyInjectionLibrary`, `SerilogLibrary`, `PropertyBagLibrary`, `SpreadsheetLibrary` (+`.Utility`, NPOI-based), `RestClient` (NSwag-generated), `DapperLibraryRest`/`DapperLibraryRestNet6` (PoC hosts).

Most projects carry their own `README.md`, packed into the NuGet package via `PackageReadmeFile`. These are the best per-project API references — read the relevant one before changing a satellite project.

## Conventions and traps

- **Identifiers are quoted through one funnel.** `IDatabaseModel.EncloseInIdentifiers` ([DatabaseModelExtension.cs](DapperLibrary/Internals/Extensions/DbContexts/Model/DatabaseModelExtension.cs)) is the only place table and column names get delimited, and it escapes the closing delimiter. All 89 call sites depend on that; never hand-roll `"[" + name + "]"`.
- **Values go through `ParameterModel` placeholders**, never string interpolation. Identifiers are the only thing interpolated into SQL.
- **Contexts must be disposed.** They hold pooled connections; `DapperContextFactory.Instance.DapperContexts` holds them only weakly, so an undisposed context is collectable but its connections stay checked out until then.
- **Multi-targeting first.** Before using any BCL API, check it exists on `net35`. The codebase guards with `#if NET35 || NET40 || NET45` / `#if NET6_0_OR_GREATER` and depends on `Net4x.*` polyfill packages (`Net4x.AsyncBridge`, `Net4x.BaseTypes`, `Net4x.Runtime.Caching`, `Net4x.Extensions.Configuration.*`, `Net4x.Extensions.Logging.Library`). JSON is `Newtonsoft.Json` on legacy TFMs and `System.Text.Json` on netstandard/net461. Dapper is pinned per-TFM (`Dapper.StrongName` 1.38 on net35, 1.50 on net4x, 2.0.123 on netstandard).
- `Nullable` and `LangVersion=latest` are enabled everywhere, and modern C# (e.g. the `field` keyword in [DapperContext.cs:61](DapperLibrary/DbContexts/DapperContext.cs#L61)) is used even in net35-targeted code — the language version is decoupled from the runtime.
- **`InternalsVisibleTo` is declared manually with full public keys** in [DapperLibrary.Base.csproj](DapperLibrary/DapperLibrary.Base.csproj) as `AssemblyAttribute` items. A new project (or test project) that touches core internals must be added there, or it will fail with inscrutable accessibility errors.
- Every sync operation has an `Async` twin. Add both when adding an operation.
- Warning suppression is broad (`NoWarn` lists in `Directory.Build.props` and each `.csproj`, including `CS8604`, `NU1603`, `MSB3277`). A clean build does not mean the code is warning-free.
- Three legacy test directories are **not** in the solution and are stale duplicates of the `*.Tests` projects — ignore them: `DependencyInjectionLibraryTests/`, `ExcelReaderTests/`, `SpreedsheetLibraryTests/`. Also unreferenced: `LoggerLibrary/`. Note the misspelling `SpreedsheetLibrary.Tests` (the *active* project) vs `SpreadsheetLibrary` (the library) — both spellings are load-bearing.
- Commit messages in this repo are empty by convention (`git commit --allow-empty-message -m ''`); do not treat history as documentation.
