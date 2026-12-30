# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this repository is

`DapperLibraries.sln` builds the `Net4x.DapperLibrary.*` NuGet family: an engine-agnostic data-access layer over ADO.NET + Dapper, built around `DapperContext` / `IDapperContext`, plus one provider project per database engine and satellite libraries (statement building, merge, archive, pivot, test-support).

Layout: libraries in `Source/`, test projects and PoC hosts in `Tests/`.

The defining constraint is **extreme multi-targeting**: core libraries build for `net35;net40;net45;net461;netstandard2.0;netstandard2.1`. Conditional compilation, the `Net4x.*` polyfill dependencies and hand-rolled async bridges all follow from that. Test projects target `net48;net8.0-windows` or `net8.0-windows` (Docker tests: `net10.0`).

## Build and test

Build with **VS18 Enterprise MSBuild** (`C:\Program Files\Microsoft Visual Studio\18\Enterprise\MSBuild\Current\Bin\MSBuild.exe`). `dotnet build`/`dotnet msbuild` fails on the legacy TFMs (`ResGen.exe not supported on .NET Core MSBuild`). There is no `global.json`. CI is [build-and-test.yml](.github/workflows/build-and-test.yml): a Windows job (build + tests) and a Linux job (`Docker.Tests`).

```powershell
MSBuild.exe DapperLibraries.sln -t:restore -p:RestorePackagesConfig=true
MSBuild.exe DapperLibraries.sln -m /property:Configuration=Release
MSBuild.exe Source\DapperLibrary\DapperLibrary.Base.csproj /property:Configuration=Debug   # single project
```

Restore is slow (minutes) because `Net4x.*` references float. **Never run two restores concurrently** — racing restores corrupt `obj/project.assets.json` (`NETSDK1005 … doesn't have a target for 'netstandard2.1'`); fix with a clean full-solution restore. An `MSB3644 "reference assemblies for v3.5 not found"` means restore failed, not missing tooling (see the NuGetAudit comment in [Directory.Build.targets](Directory.Build.targets)).

Tests are xUnit (`Net4x.XunitTests` + `Microsoft.NET.Test.Sdk`, `NSubstitute`). The VSTest adapter is injected for every `IsTestProject` by [Directory.Build.targets](Directory.Build.targets); without it `dotnet test` reports "No test is available". Test projects can be run with `dotnet test`:

```powershell
dotnet test Tests\DapperLibrary.Tests\DapperLibrary.Tests.csproj -f net8.0-windows
dotnet test Tests\DapperLibrary.Tests\DapperLibrary.Tests.csproj --filter "FullyQualifiedName~DapperContextTests"
dotnet test Tests\DapperLibrary.Tests\DapperLibrary.Tests.csproj --filter "FullyQualifiedName~DapperContextTests.BeginTransaction_Commits_Successfully"
```

- Tests mutating `DapperContextFactory.Instance` (process-wide static) must be in `[Collection("Non-Parallel Collection")]` ([NonParallelCollectionDefinitionClass.cs](Tests/DapperLibrary.Tests/NonParallelCollectionDefinitionClass.cs)).
- External prerequisites: `SqlServer.Tests` needs LocalDB (or Docker); `Docker.Tests` needs a running Docker daemon (Testcontainers). `Paradox.Tests` / `Access.Tests` need nothing (temp files).
- `DapperLibrary.Paradox` / `DapperLibrary.Access` consume `Paradox.Data.ParadoxClient` / `Access.Data.AccessClient` from the sibling repos `D:\CommonLibrary\NetStandard.Data.ParadoxClient` / `D:\CommonLibrary\Access.Data.AccessClient` via the shared `Packages` feed — build that repo in Release first when changing both. Same-day repacks keep the version number: pack with a forced rebuild and delete the version's folder from `~/.nuget/packages`, or restore keeps the old copy.

## Versioning and packaging

- **Pack only in Release.** `GeneratePackageOnBuild` is Release-only ([Directory.Build.props](Directory.Build.props)) and re-forced to `false` for non-Release in [Directory.Build.targets](Directory.Build.targets), because the per-project `Net4x.NuGetUtility` props set it unconditionally. Override with `-p:GeneratePackageOnBuild=true`.
- Output goes to `Packages\` — a symlink to `D:\Starb\Packages`, also the `Local` feed in [Nuget.Config](Nuget.Config), shared with other repositories.
- `PackageId` = `Net4x.$(MSBuildProjectName)`; version = `$(CoreDapperLibraryVersion)` (from [Directory.NuGet.props](Directory.NuGet.props)) + a `yyDDD` date `VersionSuffix`.
- [Directory.NuGet.props](Directory.NuGet.props) is a huge shared property bag of `<XxxVersion>` variables, **not** Central Package Management. References look like `Version="$(SomethingVersion).$(VersionBuildSuffix)"`; `VersionBuildSuffix` defaults to `*` (float to latest local build). Pin for releases with `-p:VersionBuildSuffix=<n>`.
- Each project has its own `Directory.Build.Props/.Targets` that chain to the root ones and import `Net4x.NuGetUtility` from the NuGet cache.
- `NuGetAudit` is disabled per project when its `TargetFrameworks` contain `net35`/`net40`/`net45` (must be one value across TFMs, else NU1105).
- All assemblies are strong-named with `SignKey.snk`.

## Architecture

### Core: `Source/DapperLibrary` (`DapperLibrary.Base.csproj`, namespace `DapperLibrary`)

`DapperContext` is a partial class ([DbContexts/](Source/DapperLibrary/DbContexts/): `.cs`, `.Cache.cs`, `.Enlistment.cs`, `.Internals.cs`, `.Operations.cs`) and a **thin facade**: it owns connection lifetime, connection-string resolution and the provider factory, and delegates everything else.

Two deliberately parallel operation surfaces:

| Surface | Entry point | Implementation |
| --- | --- | --- |
| Default connection | `context.Operations.Xxx(...)` | `Internals/DbContexts/DefaultConnection/Operations.*.cs` |
| Named connection | `context["OtherDb"].Xxx(...)` → `ICustomConnection` | `Internals/DbContexts/CustomConnection/ConnectionOperations.*.cs` |

Both are one-file-per-operation, mirrored by one interface file per operation under `Interfaces/DbContexts/Operations/`. Adding an operation usually touches four files (interface, its `.DefaultConnection` counterpart, both implementations) — plus the `Async` twin of each.

- **`DapperContextFactory.Instance`** ([Factory/DapperContextFactory.cs](Source/DapperLibrary/Factory/DapperContextFactory.cs)) — static singleton `IDapperContextFactory`. Internals via the cast `((DapperContextFactoryInternal)DapperContextFactory.Instance)` (used throughout code and tests). Holds global mutable defaults (`DefaultConnectionString`, `DefaultConnectionStringToRead`, `PostCreateDatabaseModel` hook that can replace a new context's `DatabaseModel`) and the live `DapperContexts` list (a `WeakDapperContextList`).
- **`ParameterModel`** ([Internals/Model/ParameterModel.cs](Source/DapperLibrary/Internals/Model/ParameterModel.cs)) — rewrites positional placeholders to provider-native parameters: `SELECT {0:out}, F1 FROM T WHERE K = {1}` → `SELECT @Par0, F1 FROM T WHERE K = @Par1`. `:out` = output parameter, copied back after execution. Prefix (`@`, `:`, `?`) comes from `IProviderFactory.ParameterModel`.
- **`Schema`** — `context.Schema` returns a fresh `DatabaseSchema`; each metadata kind is an indexer class in [DbContexts/Schema/](Source/DapperLibrary/DbContexts/Schema/) (`ColumnNames["Orders"]`, `ColumnType["Orders","Date"]`, …). Reads cached via `CacheUtility` keyed `{connectionString}_{table}_{kind}`; DDL paths call `CleanCacheForTable`.
- **Connection lifetime** — connections tracked per connection-string name in `Behavior.Connections`. Executing while a `DbDataReader` is open allocates a *new* connection. `CloseConnection` (`AsSoonAsPossible` / `WhenDataReaderCloses` / `AtDispose`) maps onto `CommandBehavior` + `Behavior.KeepOpen`.
- **Entity mapping** — [Attributes/](Source/DapperLibrary/Attributes/): `TableName`, `ColumnName`, `PrimaryKey(position)`, `Timestamp`, consumed by `DatabaseModel` / `ParameterModel`.

### Provider projects

`SqlServer`, `SQLite`, `MySql`, `Postgres`, `Oracle`, `Firebird`, `Paradox`, `Access`, `Odbc`, `OleDb`, `Generic`, `Mock` share one shape:

```
XxxDapperContext      : DapperContext          // + static Use() / UseOnce() registration helpers
XxxProviderFactory    : ProviderFactoryBase    // wraps the ADO.NET DbProviderFactory; CreateDatabaseModel
XxxDatabaseModel      : IDatabaseModel         // SQL dialect: identity syntax, datetime literals
XxxDatabaseModelTypes / XxxDatabaseEnumTypes   // CLR <-> DB type maps
Extensions/XxxConnectionExtension.cs
```

Reference implementation: [SqlDapperContext.cs](Source/DapperLibrary.SqlServer/DbContexts/SqlDapperContext.cs) — copy its `Use()`/`UseOnce()`/`ContextCreated` wiring for a new engine. `UseOnce()` = `Use()` + a `Disposed` handler that unregisters the creator. Cross-provider changes typically touch every provider (see recent commits).

### Satellite projects

- `Extensions.Base` — extensions over `IDapperContext` / `DataTable` / `IDataReader`; pervasive `Xxx.cs` (explicit connection-string name) + `Xxx.DefaultConnection.cs` (context default) pairing.
- `Extensions.DependencyInjection` — DI registration for contexts.
- `StatementBuilder` — CREATE/SELECT/WHERE/MERGE generation from `DataTable`/`DbDataReader` metadata. `MergeUtility` — upsert engine (`MergeDataTable`) on top of it.
- `Archive` (project `DapperLibrary.Extensions.Archive`) — prefix-based archive tables. `Pivot` — in-memory `DataTable` pivoting.
- Test-support stack: `InMemory` (SQLite in-memory) → `Mock` (fake ADO.NET provider) → `MockSqlServer` (LocalDB `.mdf`, optional Testcontainers) → `Docker` (Testcontainers for SQL Server/Postgres/MySQL/Oracle/Firebird) → `Installation` (MSI/Docker presence detection).
- `Tests/DapperLibraryRest`, `DapperLibraryRestNet6`, `RestClient` (NSwag-generated) — PoC hosts, not test suites.

Each package's README is `docs/<PackageId>.md` (index: [docs/README.md](docs/README.md)), linked into the project and packed as `README.md` — the best per-project API reference; read it before changing a satellite.

## Conventions and traps

- **Identifiers are quoted through one funnel**: `IDatabaseModel.EncloseInIdentifiers` ([DatabaseModelExtension.cs](Source/DapperLibrary/Internals/Extensions/DbContexts/Model/DatabaseModelExtension.cs)), which escapes the closing delimiter. Never hand-roll `"[" + name + "]"`.
- **Values go through `ParameterModel` placeholders**, never interpolation; only identifiers are interpolated.
- **Contexts must be disposed** — the weak registry lets an undisposed context be collected, but its pooled connections stay checked out until then.
- **Synchronous wrappers over async code** open with `using var blockingCall = BlockingCall.Enter();` ([BlockingCall.cs](Source/DapperLibrary/Internals/Tasks/BlockingCall.cs)) before starting the task they wait for; without it they deadlock on a UI thread.
- **Multi-targeting first.** Check any BCL API exists on `net35`. Guards: `#if NET35 || NET40 || NET45` / `#if NET6_0_OR_GREATER`. Polyfills: `Net4x.AsyncBridge`, `Net4x.BaseTypes`, `Net4x.Runtime.Caching`, `Net4x.Extensions.Configuration.*`, `Net4x.Extensions.Logging.Library`. JSON: `Newtonsoft.Json` on legacy TFMs, `System.Text.Json` on netstandard/net461. Dapper pinned per TFM (`Dapper.StrongName` 1.38 net35, 1.50 net4x, 2.0.123 netstandard). Non-netstandard TFMs set `DisableImplicitFrameworkReferences`.
- `Nullable` + `LangVersion=latest` everywhere; modern C# (e.g. `field` keyword, [DapperContext.cs:61](Source/DapperLibrary/DbContexts/DapperContext.cs#L61)) is used even in net35 code.
- **`InternalsVisibleTo` is declared manually with full public keys** as `AssemblyAttribute` items in [DapperLibrary.Base.csproj](Source/DapperLibrary/DapperLibrary.Base.csproj). A new project touching core internals must be added there, or it fails with inscrutable accessibility errors.
- Broad `NoWarn` lists (root props and each `.csproj`, incl. `CS8604`, `NU1603`, `MSB3277`): a clean build is not warning-free.
- Commit messages are empty by convention (`git commit --allow-empty-message -m ''`); history is not documentation.
