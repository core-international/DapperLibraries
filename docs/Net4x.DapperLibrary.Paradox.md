# DapperLibrary.Paradox

DapperLibrary provider for Paradox tables, over the fully managed `Paradox.Data.ParadoxClient` ADO.NET provider (no BDE, no ODBC).

## Types

| Type | Role |
| --- | --- |
| `ParadoxDapperContext` | `DapperContext` for Paradox; `Use()` / `UseOnce()` register it with `DapperContextFactory.Instance` |
| `ParadoxProviderFactory` | Wraps `ParadoxClientFactory`; forwards `ParadoxDataAdapter.RowUpdating` / `RowUpdated` |
| `ParadoxDatabaseModel`, `ParadoxDatabaseModelTypes`, `ParadoxDatabaseEnumTypes` | Dialect, SQL type names, `ParadoxDbType` map |
| `ParadoxConnectionExtension.ToDapperContext()` | Context over a caller-owned `ParadoxConnection` |

## Usage

The connection string's `Data Source` is a **directory**; every `.DB` in it is a table.

```csharp
ParadoxDapperContext.Use(@"Data Source=C:\Data\Tables", "Paradox.Data.ParadoxClient");
using var context = DapperContextFactory.Instance.CreateDapperContext();

// or around an existing connection
using var connection = new ParadoxConnection(@"Data Source=C:\Data\Tables");
using var context2 = connection.ToDapperContext();
```

## Dialect

| Setting | Value |
| --- | --- |
| Identifier delimiters | `"` … `"` |
| Parameter prefix | `@` (`@Par0`, `@Par1`, …) |
| Statement terminator | `;` — one statement per command, the provider has no batches |
| Datetime literal | `CAST('yyyy-MM-dd HH:mm:ss' AS TIMESTAMP)` |
| `Max` (default string size) | `255` — the widest Alpha field |
| `IdentityInitializer` | `null` — auto-increment is a field type (`AUTOINC`), not an expression |

Type names: `Int64` → `DECIMAL(19,0)` (Paradox has no 64-bit integer; BCD keeps it exact), `Int32` → `INTEGER`, `Bool` → `LOGICAL`, `DateTime` → `TIMESTAMP`, `Guid` → `CHAR(36)`, `double`/`float` → `NUMBER`, text → `VARCHAR(n)` / `MEMO`, binary → `BYTES(n)` / `BLOB`.

## Limits (from the provider)

- No subqueries, `EXISTS`, CTEs, views, stored procedures, multi-statement batches, `@@IDENTITY`.
- Empty and NULL are the same on disk (an empty Alpha reads back as NULL).
- Transactions are an undo journal; only `IsolationLevel.Serializable`.
- The generic `DataTable` → `CREATE TABLE` generator emits SQL Server `IDENTITY(seed,step)` for auto-increment columns, which Paradox rejects: declare those tables with `AUTOINC` columns yourself.
