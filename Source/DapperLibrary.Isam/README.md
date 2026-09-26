# DapperLibrary.Isam

DapperLibrary provider for the non-Access Jet/ACE ISAM formats — Text/CSV, dBASE, FoxPro, HTML and Lotus — over the
fully managed `Isam.Data.IsamClient` ADO.NET provider (no Jet, ACE, OLE DB, ODBC or native code).

Excel workbooks are the same provider but a separate package: `Net4x.DapperLibrary.Excel`.

## Types

| Type | Role |
| --- | --- |
| `IsamDapperContext` | `DapperContext` for an ISAM source; `Use()` / `UseOnce()` register it with `DapperContextFactory.Instance` |
| `IsamProviderFactory` | Wraps `IsamClientFactory`; forwards `IsamDataAdapter.RowUpdating` / `RowUpdated` |
| `IsamDatabaseModel`, `IsamDatabaseModelTypes`, `IsamDatabaseEnumTypes` | Dialect, SQL type names, `IsamDbType` map |
| `IsamConnectionExtension.ToDapperContext()` | Context over a caller-owned `IsamConnection` |

## Usage

One context serves every format: which one you get is the connection string's business, exactly as with the
provider. `Data Source` is a directory for the multi-file formats and a file for the single-document ones.

```csharp
IsamDapperContext.Use(@"Data Source=C:\Data\Tables;Extended Properties=""dBASE IV;""", "Isam.Data.IsamClient");
using var context = DapperContextFactory.Instance.CreateDapperContext();

// or around an existing connection
using var connection = new IsamConnection(@"Data Source=C:\Data\Tables;Extended Properties=""dBASE IV;""");
using var context2 = connection.ToDapperContext();
```

| Format | `Data Source` | Written as |
| --- | --- | --- |
| Text | a directory | `Extended Properties="Text;"` (`FMT=`, `CharacterSet=`, …) |
| dBASE | a directory | `Extended Properties="dBASE IV;"` |
| FoxPro | a directory or a `.dbc` | `Extended Properties="FoxPro 2.6;"` / `"Visual FoxPro;"` |
| HTML | an `.htm`/`.html` file | `Format=Html` |
| Lotus | a directory of `.wk*`, or one file | `Format=Lotus` |

A connection string written for `Microsoft.Jet.OLEDB.4.0` or `Microsoft.ACE.OLEDB.12.0` works unchanged.

## Dialect

One dialect covers every format: they all run the same Jet SQL engine, the one
`Access.Data.AccessClient` runs on.

| Setting | Value |
| --- | --- |
| Identifier delimiters | `[` … `]` |
| Parameter prefix | `@` (`@Par0`, `@Par1`, …) |
| Statement terminator | `;` — one statement per command, the provider has no batches |
| Datetime literal | `#yyyy-MM-dd HH:mm:ss#` |
| `Max` (default string size) | `255` — past it a column is a Memo |
| `IdentityInitializer` | `null` — no ISAM numbers a `COUNTER` column; the INSERT states the key |

Type names: `Int64` → `BIGINT`, `Int32` → `INTEGER`, `Bool` → `BIT`, `DateTime` → `DATETIME`, `Guid` → `GUID`,
`Single` → `REAL`, `Double` → `DOUBLE`, text → `CHAR(n)` / `VARCHAR(n)` / `LONGTEXT`, binary → `BINARY(n)` /
`LONGBINARY`, unsigned 32/64-bit → `DECIMAL(10,0)` / `DECIMAL(20,0)`.

## Limits (from the provider and the formats)

- No views, no stored procedures, no relationships: those schema collections come back empty and
  `CommandType.StoredProcedure` is refused.
- What a format cannot express is refused rather than approximated, and a table that cannot be written safely
  opens read-only.
- **Table names come back decorated** by format: a text table as `TestTable#csv`, a worksheet as `TestTable$`.
  Match on the bare name when reading `Schema.TableNames`.
- dBASE and FoxPro have one numeric field type: `BYTE`/`SMALLINT`/`INTEGER`/`BIGINT` all become an `N` field wide
  enough for their range and read back as a Long. `GUID` becomes a 36-character `C` field. Only a FoxPro table can
  hold Date/Time Extended.
- dBASE `DELETE` flags the record, as dBASE does; indexes (`.ndx`/`.mdx`/`.cdx`) are left untouched and never used
  for seeks.
- A dBASE `DATETIME` column is a `D` field: it holds the date and drops the time. Only FoxPro keeps both.
- A dBASE numeric column reads back as a `decimal` whatever it was declared as — `Convert.ToDouble`, don't cast.
- **`SaveDataTable` inserts only.** An ISAM table has no primary key for a SELECT to report, so ADO.NET cannot
  generate an UPDATE or a DELETE for one; setting `DataTable.PrimaryKey` does not help, since the builder asks the
  SelectCommand's schema. Change existing rows with an UPDATE statement of your own.
- HTML and Lotus writes regenerate the document, so one holding more than its tables is read-only. Lotus reads and
  writes WK1; WK3 and WK4 are refused with the version they declare.
