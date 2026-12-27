# DapperLibraries

An engine-agnostic data-access layer for .NET, built on ADO.NET and [Dapper](https://github.com/DapperLib/Dapper) and published as the `Net4x.DapperLibrary.*` NuGet packages.

- **One API for many databases**: SQL Server, PostgreSQL, MySQL, Oracle, Firebird, SQLite, Access, Excel, Paradox, dBASE, CSV, ODBC, OLE DB and more.
- **Old and new .NET**: the core packages target .NET Framework 3.5, 4.0, 4.5 and 4.6.1, and .NET Standard 2.0 and 2.1. Some providers support fewer frameworks.
- **Less plumbing**: connection lifetime, provider-specific parameters and cached schema metadata are handled for you.
- **Testable**: in-memory, mock, LocalDB and Docker contexts share the same interface.

## Quick start

Install the package for your database, for example `Net4x.DapperLibrary.SqlServer`:

```csharp
using DapperLibrary.Factory;
using DapperLibrary.SqlServer.DbContexts;

// Once, at startup
SqlDapperContext.Use(connectionString, "Microsoft.Data.SqlClient"); // "System.Data.SqlClient" on .NET Framework 3.5-4.5

// Wherever you need data
using var context = DapperContextFactory.Instance.CreateDapperContext()!;

var orders = context.Operations.Query<Order>(
    "SELECT * FROM Orders WHERE CustomerId = {0}", customerId);

context.Operations.SetData(
    "UPDATE Orders SET Status = {0} WHERE Id = {1}", "Shipped", orderId);
```

`{0}` and `{1}` are not string formatting: they become real database parameters, in the syntax of the current provider. Most operations also have an `Async` version.

Always dispose contexts. An abandoned one keeps its pooled connections checked out until it is garbage collected.

## Documentation

**[Browse the documentation of every package](docs/README.md)**, or go straight to:

- [Core concepts](docs/Net4x.DapperLibrary.Base.md): contexts, connection strings, parameters, schema and entity mapping
- [Dependency injection](docs/Net4x.DapperLibrary.Extensions.DependencyInjection.md)
- [Merging data](docs/Net4x.DapperLibrary.MergeUtility.md)
- [Testing without a database server](docs/Net4x.DapperLibrary.InMemory.md)

## Repository layout

| Path | Contents |
| --- | --- |
| `Source/` | The libraries, one project per package |
| `Tests/` | Test projects and sample REST hosts |
| `docs/` | Package documentation, also packed as each package's README |
| `Packages/` | Local NuGet feed that receives the built packages |

## Building

Use MSBuild from Visual Studio 2026. `dotnet build` fails on the older target frameworks.

```powershell
MSBuild.exe DapperLibraries.sln -t:restore -p:RestorePackagesConfig=true
MSBuild.exe DapperLibraries.sln -m /property:Configuration=Release
```

Release builds also write the NuGet packages to `Packages/`. Use `Configuration=Debug` to compile without packing.

## Testing

Tests use xUnit and run with `dotnet test`, one project at a time:

```powershell
dotnet test Tests\DapperLibrary.Tests\DapperLibrary.Tests.csproj -f net8.0-windows
```

`DapperLibrary.SqlServer.Tests` needs LocalDB or Docker, and `DapperLibrary.Docker.Tests` needs a running Docker daemon.

## License

Apache-2.0, as declared in the package metadata.
