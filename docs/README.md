# DapperLibrary documentation

One page per NuGet package, named after its package ID. Each page is also the README shipped inside that package.

New here? Start with [Net4x.DapperLibrary.Base](Net4x.DapperLibrary.Base.md), then read the page of the provider for your database.

## Repository documentation

| Repository |
| --- |
| [DapperLibraries](Repo.md) |

## Core

| Package | Description |
| --- | --- |
| [Net4x.DapperLibrary.Base](Net4x.DapperLibrary.Base.md) | `DapperContext` / `IDapperContext`: connections, parameters, schema metadata, queries and persistence |
| [Net4x.DapperLibrary.Extensions.Base](Net4x.DapperLibrary.Extensions.Base.md) | Extensions over `IDapperContext`, `DataTable`, `DataRow` and `IDataReader` |
| [Net4x.DapperLibrary.Extensions.DependencyInjection](Net4x.DapperLibrary.Extensions.DependencyInjection.md) | Registration of contexts and connection strings in a DI container |

## Database servers and embedded databases

| Package | Database |
| --- | --- |
| [Net4x.DapperLibrary.SqlServer](Net4x.DapperLibrary.SqlServer.md) | SQL Server |
| [Net4x.DapperLibrary.Postgres](Net4x.DapperLibrary.Postgres.md) | PostgreSQL |
| [Net4x.DapperLibrary.MySql](Net4x.DapperLibrary.MySql.md) | MySQL |
| [Net4x.DapperLibrary.Oracle](Net4x.DapperLibrary.Oracle.md) | Oracle |
| [Net4x.DapperLibrary.Firebird](Net4x.DapperLibrary.Firebird.md) | Firebird |
| [Net4x.DapperLibrary.SQLite](Net4x.DapperLibrary.SQLite.md) | SQLite |

## File-based sources

These use fully managed providers, with no Jet, ACE, BDE or Office installation.

| Package | Source |
| --- | --- |
| [Net4x.DapperLibrary.Access](Net4x.DapperLibrary.Access.md) | Microsoft Access (`.mdb`, `.accdb`) |
| [Net4x.DapperLibrary.Excel](Net4x.DapperLibrary.Excel.md) | Excel workbooks (`.xlsx`, `.xls`) |
| [Net4x.DapperLibrary.Isam](Net4x.DapperLibrary.Isam.md) | Text/CSV, dBASE, FoxPro, HTML and Lotus |
| [Net4x.DapperLibrary.Paradox](Net4x.DapperLibrary.Paradox.md) | Paradox tables |

## Generic providers

| Package | Description |
| --- | --- |
| [Net4x.DapperLibrary.Odbc](Net4x.DapperLibrary.Odbc.md) | Any ODBC driver |
| [Net4x.DapperLibrary.OleDb](Net4x.DapperLibrary.OleDb.md) | Any OLE DB provider |
| [Net4x.DapperLibrary.Generic](Net4x.DapperLibrary.Generic.md) | Any other ADO.NET `DbProviderFactory` |

## Data utilities

| Package | Description |
| --- | --- |
| [Net4x.DapperLibrary.StatementBuilder](Net4x.DapperLibrary.StatementBuilder.md) | Generates `CREATE TABLE`, `SELECT`, `WHERE` and merge statements from in-memory data |
| [Net4x.DapperLibrary.MergeUtility](Net4x.DapperLibrary.MergeUtility.md) | Merges a `DataTable` or data reader into a table: insert, update and optional delete |
| [Net4x.DapperLibrary.Extensions.Archive](Net4x.DapperLibrary.Extensions.Archive.md) | Moves existing rows to archive tables before saving new data |
| [Net4x.DapperLibrary.Pivot](Net4x.DapperLibrary.Pivot.md) | Pivots a `DataTable` in memory |

## Test support

| Package | Description |
| --- | --- |
| [Net4x.DapperLibrary.InMemory](Net4x.DapperLibrary.InMemory.md) | Context over an in-memory SQLite database |
| [Net4x.DapperLibrary.Mock](Net4x.DapperLibrary.Mock.md) | Context over a mock ADO.NET provider, with no database |
| [Net4x.DapperLibrary.MockSqlServer](Net4x.DapperLibrary.MockSqlServer.md) | Disposable SQL Server databases on LocalDB, or in Docker on modern .NET |
| [Net4x.DapperLibrary.Docker](Net4x.DapperLibrary.Docker.md) | Disposable SQL Server, PostgreSQL, MySQL, Oracle and Firebird containers |
| [Net4x.DapperLibrary.Installation](Net4x.DapperLibrary.Installation.md) | Detects and installs MSI-based prerequisites, and checks for Docker |

## Adding a page

Name the file `<PackageId>.md`, link it from this index, and pack it from the project file:

```xml
<PropertyGroup>
    <PackageReadmeFile>README.md</PackageReadmeFile>
</PropertyGroup>
<ItemGroup>
    <None Include="..\..\docs\Net4x.DapperLibrary.Xxx.md" Link="README.md" Pack="true" PackagePath="\README.md" />
</ItemGroup>
```
