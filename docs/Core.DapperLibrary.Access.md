# DapperLibrary.Access

DapperLibrary provider for Microsoft Access (`.mdb`, `.accdb`), over the fully managed `Access.Data.AccessClient` ADO.NET provider (no ACE/Jet, OLE DB or ODBC).

Targets `net461`, `netstandard2.0`, `netstandard2.1` — the frameworks `Access.Data.AccessClient` supports.

## Types

| Type | Role |
| --- | --- |
| `AccessDapperContext` | `DapperContext` for Access; `Use()` / `UseOnce()` register it with `DapperContextFactory.Instance` |
| `AccessProviderFactory` | Wraps `AccessClientFactory`; forwards `AccessDataAdapter.RowUpdating` / `RowUpdated` |
| `AccessDatabaseModel`, `AccessDatabaseModelTypes`, `AccessDatabaseEnumTypes` | Dialect, SQL type names, `AccessDbType` map |
| `AccessConnectionExtension.ToDapperContext()` | Context over a caller-owned `AccessConnection` |

## Usage

```csharp
AccessDapperContext.Use(@"Data Source=C:\Data\Northwind.accdb", "Access.Data.AccessClient");
using var context = DapperContextFactory.Instance.CreateDapperContext();

// or around an existing connection
using var connection = new AccessConnection(@"Data Source=C:\Data\Northwind.accdb");
using var context2 = connection.ToDapperContext();
```

`AccessConnection.CreateDatabase(path)` creates an empty file (format from the extension).

## Dialect

| Setting | Value |
| --- | --- |
| Identifier delimiters | `[` … `]` |
| Parameter prefix | `@` (`@Par0`, `@Par1`, …) |
| Statement terminator | `;` (batches allowed) |
| Datetime literal | `#yyyy-MM-dd HH:mm:ss#` |
| `Max` (default string size) | `255` — the widest Short Text |
| `IdentityInitializer` | `null` — AutoNumber is a column type (`COUNTER`, `AUTOINCREMENT(seed, step)`) |

Type names: `Int64` → `BIGINT` (Large Number: Access 2016+ `.accdb` only), `Int32` → `INTEGER`, `Bool` → `BIT`, `DateTime` → `DATETIME`, `Guid` → `GUID`, text → `VARCHAR(n)` / `LONGTEXT`, fixed binary → `BINARY(n)` (zero-padded to `n`, as ACE), variable binary / image → `LONGBINARY`, unsigned 32/64-bit → `DECIMAL(10,0)` / `DECIMAL(20,0)`.

## Limits

- No `@@IDENTITY`: read the new AutoNumber back with a `SELECT MAX(...)` or a keyed query.
- `Schema.TableNames` comes from the provider's `Tables` collection and includes the `MSys*` system tables.
- The generic `DataTable` → `CREATE TABLE` generator emits SQL Server `IDENTITY(seed,step)` for auto-increment columns, which Access SQL rejects: declare those tables with `COUNTER` / `AUTOINCREMENT` yourself.
- Provider limits (sort orders, encryption, concurrent writers from other processes) are listed in the `Access.Data.AccessClient` README.
