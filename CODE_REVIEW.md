# Code review — DapperLibraries

Review date: 2026-07-26 · Branch `master` @ `cee3cd5` · ~817 C# files across 45 projects.

Scope: the core `DapperLibrary` data-access layer and the solution-wide build/packaging setup, with spot checks into `Extensions.Base`, `StatementBuilder`, `MergeUtility` and the test projects. Findings are ordered by severity. Every claim below cites the file and line it came from.

---

## Summary

The library has a coherent and genuinely useful shape: a provider-agnostic `IDapperContext` facade, a clean five-type contract per database engine, and an unusually broad target-framework matrix (`net35` → `net10.0`) that is clearly hard-won. 679 `[Fact]`/`[Theory]` tests across 242 test files is a real asset, and the per-project READMEs are better than most repositories of this size have.

The problems cluster in three areas, and they compound each other:

1. **Resource and object lifetime.** Contexts are rooted in a process-wide static list, connections without an open reader are never closed, and the finalizer safety-net advertised in the documentation cannot fire. This is the most consequential group — it produces symptoms (connection-pool exhaustion, unbounded memory) that surface only in long-running production processes, which is exactly where this library is meant to be used.
2. **Global mutable state.** A static factory singleton holds connection-string defaults that silently override per-context configuration. This is why the test suite needs a `Non-Parallel Collection` and why `IDapperContextFactory`/`IDapperContext` are not actually substitutable despite being interfaces.
3. **Build reproducibility.** Floating `*` package versions, disabled NuGet auditing, package generation into a shared machine-global feed, no CI, and a build script that commits and pushes. A rebuild of the same commit is not guaranteed to produce the same binaries.

None of these require a rewrite. Items 1 and 2 are localized to perhaps a dozen files; item 3 is configuration.

---

## Critical

### C1 — Every `DapperContext` is rooted forever in a static list; the documented finalizer safety-net cannot run

[DapperContext.cs:320-330](DapperLibrary/DbContexts/DapperContext.cs#L320-L330) adds `this` to `DapperContextFactory.Instance.DapperContexts` in the constructor path. `DapperContextFactory.Instance` is a `static ... { get; } = new DapperContextFactoryInternal()` ([DapperContextFactory.cs:7](DapperLibrary/Factory/DapperContextFactory.cs#L7)), so that list is a GC root for the process lifetime. Removal happens **only** in `Dispose()` ([DapperContext.cs:180-183](DapperLibrary/DbContexts/DapperContext.cs#L180-L183)).

Two consequences:

- A context that is not explicitly disposed is never collected. In a request-scoped application this is unbounded memory growth plus unbounded retained `DbConnection` objects.
- The finalizer at [DapperContext.cs:332-335](DapperLibrary/DbContexts/DapperContext.cs#L332-L335) can *never* run, because the object is always strongly reachable. [DapperLibrary/README.md:109](DapperLibrary/README.md#L109) tells users the opposite: *"If a `DapperContext` is not explicitly disposed, its finalizer will still attempt to close open connections when the GC collects the object."* Users relying on that sentence will leak connections silently.

Fix: hold `WeakReference<IDapperContext>` in the list (and prune dead entries), or drop the registry entirely if it only exists for diagnostics. Then correct the README.

### C2 — `Behavior.Dispose()` leaks every connection that has no open data reader

[Behavior.cs:24-47](DapperLibrary/Internals/Model/Behavior.cs#L24-L47):

```csharp
foreach (var tuple in Connections[connectionString!])
{
    if (tuple.DataReader != null)   // ← only readers' connections are closed
    {
        try { tuple.Connection.Close(); }
        catch (Exception e) { Console.WriteLine(e); }
    }
}
Connections.Clear();
```

The common case is the opposite of what this guards: `CreateConnection` stores new connections with a `null` reader ([DapperContext.cs:283-284](DapperLibrary/DbContexts/DapperContext.cs#L283-L284)). So a context that ran plain queries disposes without closing anything, then clears the dictionary and drops the only handles to those connections. They stay checked out of the ADO.NET pool until the underlying objects are finalized — which, per C1, may be never. The user-visible symptom is `Timeout expired. The timeout period elapsed prior to obtaining a connection from the pool`, far from the cause.

Secondary problems in the same method: connections are `Close()`d but never `Dispose()`d, and the catch block writes to `Console` — a library should not print to stdout.

Fix: invert the condition (close/dispose *all* tracked connections), dispose rather than close, and route the swallowed exception to the existing logging abstraction.

### C3 — Identifier quoting does not escape the delimiter, permitting SQL injection through table and column names

[DatabaseModelExtension.cs:338-355](DapperLibrary/Internals/Extensions/DbContexts/Model/DatabaseModelExtension.cs#L338-L355) wraps a name in the provider's delimiters but never doubles an embedded closing delimiter:

```csharp
if (name != null && !name.EndsWith(databaseModel.EndDelimiter))
    name = $"{name}{databaseModel.EndDelimiter}";
```

For SQL Server, `Orders] ; DROP TABLE Audit --` becomes `[Orders] ; DROP TABLE Audit --]`, which is two statements. The correct transform is `name.Replace("]", "]]")` before wrapping (and the provider-appropriate equivalent for backticks and double quotes). The leading guard is also wrong in the same way: a name that already *starts* with `[` is passed through without quoting its interior.

The result is interpolated straight into DDL/DML at [DeleteExtensionsInternal.cs:33](DapperLibrary/Internals/Extensions/DbContexts/DataRows/DeleteExtensionsInternal.cs#L33), [InsertExtensionsInternals.cs:47](DapperLibrary/Internals/Extensions/DbContexts/DataRows/InsertExtensionsInternals.cs#L47), [DeleteRowsByPrimaryKeysExtension.cs:70](DapperLibrary.Extensions.Base/Extensions/DbContexts/ByPrimaryKey/DeleteRowsByPrimaryKeysExtension.cs#L70) and [CreateStatementHelperInternal.cs:51,59,134,424](DapperLibrary.StatementBuilder/Internals/StatementBuilder/CreateStatementHelperInternal.cs#L51).

This is not theoretical for this codebase. `SaveDataTable` derives the target table from `DataTable.TableName`, and the sibling `SpreadsheetLibrary` exists to build `DataTable`s from user-supplied Excel and CSV files — sheet name to table name to SQL is a plausible path. Values are correctly parameterised throughout; it is only identifiers that are unsafe.

Fix: escape the delimiter inside `EncloseInIdentifiers`, and add a whitelist/length check for names that reach DDL paths.

---

## High

### H1 — The finalizer runs the full `Dispose()` body, including locks and event dispatch

[DapperContext.cs:332-335](DapperLibrary/DbContexts/DapperContext.cs#L332-L335) is `~DapperContext() { Dispose(); }`, and `Dispose()` ([177-187](DapperLibrary/DbContexts/DapperContext.cs#L177-L187)) touches managed state (`Behavior.Dispose()`), takes a lock on a shared static list, and raises the `Disposed` event.

On the finalizer thread this is three separate hazards: subscribers may resurrect the object, `lock` on a contended static can stall or deadlock the single finalizer thread for the whole process, and any exception thrown from a finalizer terminates the process. There is also no `disposedValue` guard, so an explicit `Dispose()` followed by anything that re-registers the object runs the body twice, and `GC.SuppressFinalize` at line 185 is only reached if nothing above it throws.

Fix: standard `Dispose(bool disposing)` pattern with an idempotency flag; the finalizer path should touch only unmanaged handles and must not raise events. Given C1, the honest resolution may be to delete the finalizer and document that disposal is mandatory.

### H2 — The global default connection string silently overrides per-context configuration

[DapperContext.cs:298-314](DapperLibrary/DbContexts/DapperContext.cs#L298-L314):

```csharp
var modelConnectionString = ConnectionStringSettings == null
    ? _configuration?.GetConnectionString(connectionStringName)
    : ConnectionStringSettings.ConnectionString;
var connectionString =
    (string.IsNullOrEmpty(factory.DefaultConnectionString)
        ? modelConnectionString
        : factory.DefaultConnectionString) ?? AlternativeConnectionString;
```

The process-wide `DefaultConnectionString` takes precedence over the connection string this specific context was constructed with. A context explicitly built against a reporting replica will transparently talk to whatever the global default points at. In a multi-tenant or multi-database process, one component setting the global redirects every other component — including, potentially, writes to the wrong tenant's database.

The precedence is almost certainly inverted by accident. Per-context settings should win; the global should be the fallback.

### H3 — Commands and connections are not disposed on the operation paths, including the error path

[Operations.GetScalar.cs:33-78](DapperLibrary/Internals/DbContexts/DefaultConnection/Operations.GetScalar.cs#L33-L78) is representative of the operation implementations:

```csharp
var dbConnection = dapperContext.CreateConnection(...);
var dbCommand = dbConnection.CreateCommand();
...
try { ... }
catch (Exception e) { throw new DapperContextException(dbCommand.DumpErrorInCommand(), e); }

if (Behavior.CommandBehavior != CommandBehavior.CloseConnection && !Behavior.KeepOpen)
    dbCommand.Connection.CloseConnection();
```

`dbCommand` is never disposed on any path. When the command throws, the conditional close is skipped entirely, so a failing query leaves its connection open — which, combined with C2, means it is never reclaimed. There is no `using` and no `try/finally`. This pattern repeats across the `Operations.*.cs` and `ConnectionOperations.*.cs` families.

Fix: `using` on the command and a `finally` for the conditional close.

### H4 — Sync and async implementations of the same operation diverge

In the same file, `GetScalar<T>` delegates to the shared implementation ([lines 20 and 30](DapperLibrary/Internals/DbContexts/DefaultConnection/Operations.GetScalar.cs#L20)) while `GetScalarAsync<T>` reimplements the entire connection/command/parameter/close flow inline ([lines 33-78](DapperLibrary/Internals/DbContexts/DefaultConnection/Operations.GetScalar.cs#L33-L78)).

Given the stated convention that every operation ships a sync and an async twin across roughly thirty operations and two connection surfaces, hand-maintained duplication of this kind guarantees drift: H3 is fixed in one path and not the other, a `CommandTimeout` change lands in one and not the other. This is the single largest maintainability risk in the core.

Fix: one implementation, with the sync entry point calling it through the existing `IRunner` bridge (which already exists for the legacy-framework async story).

### H5 — Public interfaces are not substitutable; the code downcasts to internal implementations

`((DapperContextFactoryInternal)DapperContextFactory.Instance)` appears throughout production code and tests — for example [DapperContext.cs:304-310](DapperLibrary/DbContexts/DapperContext.cs#L304-L310) and [DapperContextTests.cs:24](DapperLibrary.Tests/DbContexts/DapperContextTests.cs#L24). The same applies to `IDapperContext`: [ParameterModel.cs:197](DapperLibrary/Internals/Model/ParameterModel.cs#L197) does `((DapperContext)context).Factory`, and [Operations.GetScalar.cs:72](DapperLibrary/Internals/DbContexts/DefaultConnection/Operations.GetScalar.cs#L72) does `((DapperContext)dapperContext).Behavior`.

So neither interface can be implemented by anything other than the one concrete class — a test double or an alternative implementation throws `InvalidCastException` at the first internal access. The interfaces document intent but do not deliver the decoupling they imply, and consumers who mock `IDapperContext` (a natural thing to do, and something the DI extension encourages) will hit this.

Fix: move the members that are actually needed onto internal interfaces the concrete types implement, and resolve through those rather than casting.

---

## Medium

### M1 — Concurrency gaps around shared collections

- `_customConnections` is read and mutated with an unguarded `ContainsKey`/`Add`/indexer sequence ([DapperContext.cs:100-111](DapperLibrary/DbContexts/DapperContext.cs#L100-L111)) even though `_lockObject` guards the connection collections a few lines away. Two threads calling `context["Other"]` concurrently can corrupt the dictionary.
- `Caching.Clear()` locks on `this` ([Caching.cs:82-89](DapperLibrary/Internals/Cache/Caching.cs#L82-L89)) — a publicly lockable object — while `GetValueFromCache` and `RemoveValueFromCache` take no lock at all, and `Default` has a public setter that can swap the `MemoryCache` out from under an in-flight read.
- `Caching.GetValueFromCache` ([Caching.cs:9-48](DapperLibrary/Internals/Cache/Caching.cs#L9-L48)) does `Contains` then `GetCacheItem` — a TOCTOU window in which an entry can expire between the two calls. It also never caches a `null` result, so a genuinely-empty schema lookup re-queries the database on every call.

### M2 — `ProviderFactoryBase` calls an abstract member from its constructor, before its own fields are set

[ProviderFactoryBase.cs:27-31](DapperLibrary/Providers/ProviderFactoryBase.cs#L27-L31):

```csharp
protected ProviderFactoryBase(DbProviderFactory clientFactory)
{
    DatabaseModel = CreateDatabaseModel.Invoke();   // abstract property, overridden in derived type
    ClientFactory = clientFactory;                  // ← set after
}
```

`CreateDatabaseModel` is `public abstract` ([line 23](DapperLibrary/Providers/ProviderFactoryBase.cs#L23)), so the derived override executes before the derived constructor body and before derived field initializers. Any derived implementation that reads `ClientFactory` — or its own state — observes `null`. This is a latent trap for the next engine someone adds.

Fix: pass the model factory into the constructor, or make `DatabaseModel` lazily initialised on first access.

### M3 — `ProviderFactoryBase.PrepareCommandParameters` breaks on SQL containing braces

[ProviderFactoryBase.cs:129-131](DapperLibrary/Providers/ProviderFactoryBase.cs#L129-L131) runs `string.Format` over the raw command text. Any literal `{` or `}` — a JSON string literal, an ODBC escape sequence like `{fn NOW()}`, a `FOR JSON` projection — raises `FormatException` from inside the data layer with no useful message. Separately, when `ParameterModel.AddIndex` is `false`, [line 123](DapperLibrary/Providers/ProviderFactoryBase.cs#L123) gives every parameter the identical name `@`.

The primary path is `ParameterModel.DefaultPrepareCommandParameters`, which does handle escaping ([ParameterModel.cs:306-318](DapperLibrary/Internals/Model/ParameterModel.cs#L306-L318)), so this base implementation is largely bypassed — but it is `public virtual` and therefore reachable. Either fix it or remove it.

### M4 — Silent-failure switches on the public surface

- `ThrowExceptions` ([DapperContext.cs:121](DapperLibrary/DbContexts/DapperContext.cs#L121)) plus the `Exception` property turns hard failures into a value a caller must remember to check. Across the 18 catch sites in the core, a caller who forgets sees a successful-looking call that wrote nothing.
- `PauseExecution` ([DapperContext.cs:115](DapperLibrary/DbContexts/DapperContext.cs#L115)) makes operations return `default` without executing ([Operations.GetScalar.cs:54-57](DapperLibrary/Internals/DbContexts/DefaultConnection/Operations.GetScalar.cs#L54-L57)). A property with this much blast radius should at minimum be named to signal it (`DryRun`) and be logged loudly when active.

### M5 — Nullable reference types are enabled but suppressed exactly where they would help

`Nullable=enable` is set on every project, yet `CS8604` (possible null reference argument) is in the solution-wide `NoWarn` at [DapperLibrary.Base.csproj:6](DapperLibrary/DapperLibrary.Base.csproj#L6), and [ParameterModel.cs:1](DapperLibrary/Internals/Model/ParameterModel.cs#L1) opens with `#pragma warning disable CS8620`. Null-forgiving `!` operators are used liberally ([ProviderFactoryBase.cs:35,40,45](DapperLibrary/Providers/ProviderFactoryBase.cs#L35), [DapperContext.cs:288](DapperLibrary/DbContexts/DapperContext.cs#L288)). The annotations are present but not enforced, which is arguably worse than not having them: they communicate a guarantee the compiler is no longer checking.

`MSB3277` (conflicting assembly versions) is also suppressed solution-wide — reasonable given the TFM matrix, but it hides genuine binding-redirect problems.

### M6 — `ArgumentException(nameof(x))` passes the parameter name as the exception *message*

Five occurrences, including [DatabaseModelExtension.cs:352](DapperLibrary/Internals/Extensions/DbContexts/Model/DatabaseModelExtension.cs#L352) and `DapperContextFactoryInternal.CreateDapperContext`. The resulting exception reads `System.ArgumentException: contextCreator` with no parameter name attached. Use `ArgumentNullException(nameof(x))` or `ArgumentException(message, nameof(x))`.

Related: `DapperContextFactoryInternal.CreateDapperContext` throws bare `new InvalidOperationException()` with no message in two places, which will be genuinely hard to diagnose from a production log.

### M7 — `Schema` allocates on every property read

[DapperContext.cs:98](DapperLibrary/DbContexts/DapperContext.cs#L98) is `public ISchema Schema => new DatabaseSchema(this);`, while every sibling (`Operations`, `Runner`, `ConnectionStrings`, and the dozen internals in [DapperContext.Internals.cs](DapperLibrary/DbContexts/DapperContext.Internals.cs)) uses the cached `field ??=` idiom. The documented usage pattern `context.Schema.ColumnNames["Orders"]` therefore allocates a `DatabaseSchema` plus its helper graph on each access, and in a loop over tables that is per-iteration garbage. Cache it like the others.

---

## Build, packaging and repository hygiene

### B1 — Builds are not reproducible

`VersionBuildSuffix` is `*` in both branches of the conditional at [Directory.Nuget.Props:6-7](Directory.NuGet.props#L6-L7) and again at [12-13](Directory.NuGet.props#L12-L13) — Debug and Release are identical, and the intent to pin Release appears to have been abandoned. Every `Net4x.*` dependency is referenced as `Version="$(SomethingVersion).*"`, so restore floats to whatever the machine's local `Packages` feed happens to hold. Two builds of the same commit on two machines can produce different binaries; a build today and a build next month certainly can.

This interacts badly with `GeneratePackageOnBuild=true` ([Directory.Build.props:8](Directory.Build.props#L8)) and the `Packages` symlink to `/d/Starb/Packages`, which is *also* registered as a NuGet source ([Nuget.Config:5](Nuget.Config#L5)): a routine Debug build of any project in any repository publishes into the shared feed that every other repository restores from. There is no separation between "I compiled something" and "I published something".

Fix, in order of value: pin `VersionBuildSuffix` for `Release`; set `GeneratePackageOnBuild` only for `Release` (or move packing to an explicit `dotnet pack`); consider a lock file (`RestorePackagesWithLockFile`).

### B2 — NuGet vulnerability auditing is disabled solution-wide

[Directory.Build.props:13](Directory.Build.props#L13) sets `NuGetAudit=false`. Combined with floating versions and a long dependency list spanning `net35`-era packages, nothing in this build will ever tell you a dependency has a published advisory. If audit was disabled because legacy TFMs produce noise, scope it: `<NuGetAudit Condition="'$(TargetFramework)'=='net35' or ...">false</NuGetAudit>`.

### B3 — `Build.bat` commits and pushes

[Build.bat:5-7](Build.bat#L5-L7):

```
git add -A
git commit -a --allow-empty-message -m ''
git push
```

The build script is also a publish-to-remote script, it stages everything including untracked files, and it writes an empty commit message unconditionally — which is why the last five commits in the log are all `''`. There is no CI, so this push is the only gate, and it verifies nothing: the script does not check the MSBuild exit code before committing, so a failed build still gets committed and pushed.

Fix: split building from publishing. If the combined script is genuinely wanted, at minimum gate the git steps on build success (`|| exit /b`) and require a message.

### B4 — No continuous integration

No `.github/workflows`, no Azure Pipelines, no `.gitlab-ci.yml`. With 679 tests already written, the gap between "tests exist" and "tests are known to pass on `master`" is pure lost value. A single workflow that runs `dotnet test` on the `net8.0-windows` TFMs of the non-Docker test projects would catch most regressions; the LocalDB and Testcontainers suites can be a separate, optional job.

### B5 — `appsettings.json` is a committed symlink to an absolute path in an unrelated project

`git ls-files -s appsettings.json` reports mode `120000` (symlink) pointing at `D:/CommonLibrary/Fenergo-MigrationTool/Sources/FenergoMigrationTool/appsettings.json`. A fresh clone on any other machine gets a dangling link into a project that is not part of this repository. Either commit a real file with placeholder values or remove it and add it to `.gitignore`.

### B6 — Committed generated and stale artifacts

- `DapperLibraries.sln.metaproj` (100 KB) is a generated MSBuild artifact and is tracked.
- `SignKey.snk` — the strong-name private key — is committed. Strong naming is an identity mechanism rather than a security boundary, so this is common practice, but it does mean anyone can produce assemblies with this identity, and it is the reason every `InternalsVisibleTo` in [DapperLibrary.Base.csproj](DapperLibrary/DapperLibrary.Base.csproj) has to carry a hardcoded 160-character public key. Worth a conscious decision rather than an accident.
- `.gitmodules` is an empty tracked file.
- Three test directories are not in the solution and duplicate active projects: `DependencyInjectionLibraryTests/`, `ExcelReaderTests/`, `SpreedsheetLibraryTests/`. `LoggerLibrary/` is referenced by nothing. All four are dead weight that a newcomer will read as current.
- Two distinct projects share the file name `DependencyInjectionLibrary.Test.csproj` (in `DependencyInjectionLibrary.Tests/` and `DependencyInjectionLibraryTests/`), so they also share an assembly name.

### B7 — `Directory.NuGet.props` is a 19,000-line shared property bag

It is a cross-repository catalogue of `<XxxVersion>` values, most of which this solution never uses. It is not Central Package Management, so there is no tooling that validates an entry against an actual reference, and a typo in a variable name silently resolves to an empty version string. Migrating to `Directory.Packages.props` with `ManagePackageVersionsCentrally` would give compiler-level validation and shrink this file to the packages this solution actually consumes. That is a large change; the cheaper interim step is to note that entries are shared and must not be reordered or pruned casually.

---

## Testing

679 test methods over 242 files is a solid base, and the arrange/act/assert discipline in [DapperContextTests.cs](DapperLibrary.Tests/DbContexts/DapperContextTests.cs) is consistent. Three observations:

- **The `Non-Parallel Collection` is a symptom, not a solution.** [NonParallelCollectionDefinitionClass.cs](DapperLibrary.Tests/NonParallelCollectionDefinitionClass.cs) disables parallelisation because tests mutate `DapperContextFactory.Instance` global state (H2, H5). Fixing the global state would let the suite parallelise, which matters as it grows.
- **Tests reach into internals via casts.** [DapperContextTests.cs:24](DapperLibrary.Tests/DbContexts/DapperContextTests.cs#L24) casts to `DapperContextFactoryInternal` to set up. That means tests are coupled to the implementation type, so refactoring the internals breaks the tests that were supposed to protect the refactoring.
- **No coverage measurement is configured**, and no test targets the resource-lifetime behaviour described in C1–C3 and H3. Those are precisely the defects that unit tests catch cheaply: assert that `Dispose()` closes tracked connections, that a throwing command does not leak, that `EncloseInIdentifiers("a]b")` produces `[a]]b]`.
- External dependencies are unmarked: `DapperLibrary.SqlServer.Tests` needs LocalDB, `DapperLibrary.Docker.Tests` needs a Docker daemon. A `[Trait("Category","RequiresDocker")]` convention would let CI select the runnable subset.

---

## What works well

Worth preserving through any refactor:

- **The provider contract.** Five types per engine (`XxxDapperContext`, `XxxProviderFactory`, `XxxDatabaseModel`, `XxxDatabaseModelTypes`, `XxxDatabaseEnumTypes`) with [SqlDapperContext](DapperLibrary.SqlServer/DbContexts/SqlDapperContext.cs) as a clear reference implementation. Adding an engine is genuinely mechanical, which is the point.
- **The one-file-per-operation split.** `Operations.Query.cs`, `Operations.SaveDataTable.cs`, and the mirrored interface files keep a very large API surface navigable. Contrast with the 927-line `SqlFormatter.cs`.
- **The parameter placeholder design.** `{0:[Name]:out,Decimal(18,2)}` in [ParameterModel.cs:19](DapperLibrary/Internals/Model/ParameterModel.cs#L19) is expressive, and the escape/restore round-trip at [306-318](DapperLibrary/Internals/Model/ParameterModel.cs#L306-L318) and [342-359](DapperLibrary/Internals/Model/ParameterModel.cs#L342-L359) handles literal braces properly.
- **The layered test-support stack.** `InMemory` → `Mock` → `MockSqlServer` → `Docker` gives consumers a real choice of fidelity-versus-speed instead of one take-it-or-leave-it fake.
- **Per-project READMEs packed into the NuGet packages** via `PackageReadmeFile`. Consumers get the documentation at the point of use.
- **The multi-targeting itself.** Shipping one API surface from `net35` to `net10.0` via the `Net4x.*` polyfill layer is difficult and is executed consistently.

---

## Suggested order of work

Sequenced so that each step makes the next one safer.

1. **C3** — escape the identifier delimiter. One method, immediate security value, trivially testable.
2. **C2 + H3** — close and dispose all tracked connections; wrap commands in `using` and the conditional close in `finally`. Add tests asserting connection counts after dispose and after a throwing command.
3. **H2** — invert the connection-string precedence so per-context settings win. Behavioural change; announce it.
4. **C1 + H1** — weak-reference the context registry, then apply the standard dispose pattern and remove or neuter the finalizer. Correct [README.md:109](DapperLibrary/README.md#L109).
5. **B3 + B4** — split `Build.bat` into build and publish, and add a CI workflow that runs the non-Docker tests. Everything after this point is verified rather than hoped.
6. **B1 + B2** — pin `VersionBuildSuffix` for Release, restrict `GeneratePackageOnBuild` to Release, re-enable `NuGetAudit` outside the legacy TFMs.
7. **H4** — collapse the duplicated sync/async implementations, starting with the operations already touched in step 2.
8. **M1, M2, M5, M6, M7** — the localized correctness and hygiene items.
9. **H5** — introduce internal interfaces to remove the downcasts. Largest structural change; worth doing only once CI exists to catch fallout.
10. **B6** — delete the dead directories and generated artifacts, fix `appsettings.json`.
