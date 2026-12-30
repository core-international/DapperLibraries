# DapperLibrary documentation

One page per NuGet package, named after its package ID. Each page is also the README shipped inside that package.

New here? Start with [Core.DapperLibrary.Base](Core.DapperLibrary.Base.md), then read the page of the provider for your database.

## Repository documentation

| Repository |
| --- |
| [DapperLibraries](Repo.md) |

## Core

| Package | Description |
| --- | --- |
| [Core.DapperLibrary.Base](Core.DapperLibrary.Base.md) | `DapperContext` / `IDapperContext`: connections, parameters, schema metadata, queries and persistence |
| [Core.DapperLibrary.Extensions.Base](Core.DapperLibrary.Extensions.Base.md) | Extensions over `IDapperContext`, `DataTable`, `DataRow` and `IDataReader` |
| [Core.DapperLibrary.Extensions.DependencyInjection](Core.DapperLibrary.Extensions.DependencyInjection.md) | Registration of contexts and connection strings in a DI container |

## Database servers and embedded databases

| Package | Database |
| --- | --- |
| [Core.DapperLibrary.SqlServer](Core.DapperLibrary.SqlServer.md) | SQL Server |
| [Core.DapperLibrary.Postgres](Core.DapperLibrary.Postgres.md) | PostgreSQL |
| [Core.DapperLibrary.MySql](Core.DapperLibrary.MySql.md) | MySQL |
| [Core.DapperLibrary.Oracle](Core.DapperLibrary.Oracle.md) | Oracle |
| [Core.DapperLibrary.Firebird](Core.DapperLibrary.Firebird.md) | Firebird |
| [Core.DapperLibrary.SQLite](Core.DapperLibrary.SQLite.md) | SQLite |

## File-based sources

These use fully managed providers, with no Jet, ACE, BDE or Office installation.

| Package | Source |
| --- | --- |
| [Core.DapperLibrary.Access](Core.DapperLibrary.Access.md) | Microsoft Access (`.mdb`, `.accdb`) |
| [Core.DapperLibrary.Excel](Core.DapperLibrary.Excel.md) | Excel workbooks (`.xlsx`, `.xls`) |
| [Core.DapperLibrary.Isam](Core.DapperLibrary.Isam.md) | Text/CSV, dBASE, FoxPro, HTML and Lotus |
| [Core.DapperLibrary.Paradox](Core.DapperLibrary.Paradox.md) | Paradox tables |

## Generic providers

| Package | Description |
| --- | --- |
| [Core.DapperLibrary.Odbc](Core.DapperLibrary.Odbc.md) | Any ODBC driver |
| [Core.DapperLibrary.OleDb](Core.DapperLibrary.OleDb.md) | Any OLE DB provider |
| [Core.DapperLibrary.Generic](Core.DapperLibrary.Generic.md) | Any other ADO.NET `DbProviderFactory` |

## Data utilities

| Package | Description |
| --- | --- |
| [Core.DapperLibrary.StatementBuilder](Core.DapperLibrary.StatementBuilder.md) | Generates `CREATE TABLE`, `SELECT`, `WHERE` and merge statements from in-memory data |
| [Core.DapperLibrary.MergeUtility](Core.DapperLibrary.MergeUtility.md) | Merges a `DataTable` or data reader into a table: insert, update and optional delete |
| [Core.DapperLibrary.Extensions.Archive](Core.DapperLibrary.Extensions.Archive.md) | Moves existing rows to archive tables before saving new data |
| [Core.DapperLibrary.Pivot](Core.DapperLibrary.Pivot.md) | Pivots a `DataTable` in memory |

## Test support

| Package | Description |
| --- | --- |
| [Core.DapperLibrary.InMemory](Core.DapperLibrary.InMemory.md) | Context over an in-memory SQLite database |
| [Core.DapperLibrary.Mock](Core.DapperLibrary.Mock.md) | Context over a mock ADO.NET provider, with no database |
| [Core.DapperLibrary.MockSqlServer](Core.DapperLibrary.MockSqlServer.md) | Disposable SQL Server databases on LocalDB, or in Docker on modern .NET |
| [Core.DapperLibrary.Docker](Core.DapperLibrary.Docker.md) | Disposable SQL Server, PostgreSQL, MySQL, Oracle and Firebird containers |
| [Core.DapperLibrary.Installation](Core.DapperLibrary.Installation.md) | Detects and installs MSI-based prerequisites, and checks for Docker |

## Adding a page

Name the file `<PackageId>.md`, link it from this index, and pack it from the project file:

```xml
<PropertyGroup>
    <PackageReadmeFile>README.md</PackageReadmeFile>
</PropertyGroup>
<ItemGroup>
    <None Include="..\..\docs\Core.DapperLibrary.Xxx.md" Link="README.md" Pack="true" PackagePath="\README.md" />
</ItemGroup>
```
