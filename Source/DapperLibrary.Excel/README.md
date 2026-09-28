# DapperLibrary.Excel

DapperLibrary provider for Excel workbooks — `.xlsx` and `.xls` — over the fully managed `Isam.Data.IsamClient`
ADO.NET provider and its Excel format (NPOI). No Jet, ACE, OLE DB, ODBC, and no Excel installation.

Built on `Net4x.DapperLibrary.Isam`, which serves the other ISAM formats (Text, dBASE, FoxPro, HTML, Lotus).

## Types

| Type | Role |
| --- | --- |
| `ExcelDapperContext` | An `IsamDapperContext` for a workbook: `ForWorkbook` / `ForDirectory` write its connection string, `Use()` / `UseOnce()` / `UseWorkbook()` register it with `DapperContextFactory.Instance`. Its static constructor registers the Excel format |
| `ExcelProviderFactory` | `IsamProviderFactory` with the workbook dialect |
| `ExcelDatabaseModel`, `ExcelDatabaseModelTypes` | The ISAM dialect with the type map a cell can actually hold |
| `ExcelConnectionExtension.ToExcelDapperContext()` | Context over a caller-owned `IsamConnection` |

## Usage

`Data Source` is a workbook file, or a directory of them; its tables are the worksheets (`Sheet1$`), ranges
(`Sheet1$A1:C10`) and named ranges.

Name the workbook and the context writes the connection string, taking the ISAM name from the extension:

```csharp
using var book  = ExcelDapperContext.ForWorkbook(@"C:\Data\book.xlsx");   // Excel 12.0 Xml
using var old   = ExcelDapperContext.ForWorkbook(@"C:\Data\book.xls");    // Excel 8.0
using var books = ExcelDapperContext.ForDirectory(@"C:\Data\Books");

var rows = book.Operations.GetDataTable("SELECT * FROM [Sheet1$]");
```

`ForWorkbook(file, isamName, headerRow, configure)` overrides any of it, `UseWorkbook(...)` registers the context
with the factory, and `ConnectionStringFor(...)` returns just the string. Or bring your own:

```csharp
ExcelDapperContext.Use(
    @"Data Source=C:\Data\book.xlsx;Extended Properties=""Excel 12.0 Xml;HDR=YES""",
    "Isam.Data.IsamClient");
using var context = DapperContextFactory.Instance.CreateDapperContext();

// or around an existing connection
using var connection = new IsamConnection(@"Data Source=C:\Data\book.xls;Extended Properties=""Excel 8.0;HDR=YES""");
using var context2 = connection.ToExcelDapperContext();
```

| Workbook | `Extended Properties` | Inferred from |
| --- | --- | --- |
| `.xlsx` | `Excel 12.0 Xml;HDR=YES` | any extension but `.xls`, and a directory |
| `.xls` | `Excel 8.0;HDR=YES` | the `.xls` extension |

`HDR` says whether the first row holds column names; `IMEX=1` reads every column as text, and `TypeGuessRows`
sets how many rows are sniffed to infer a column's type.

The method is `ToExcelDapperContext`, not `ToDapperContext`: the receiver is `IsamConnection`, which
`DapperLibrary.Isam` already extends with `ToDapperContext`, and one name over one receiver in two namespaces
would be ambiguous.

## Dialect

The same Jet SQL as `DapperLibrary.Isam` — `[` … `]`, `@Par0`, `#yyyy-MM-dd HH:mm:ss#`, `Max` 255,
`IdentityInitializer` null — with the type map narrowed to what a cell holds.

| CLR type | Column | Why |
| --- | --- | --- |
| `long` | `DECIMAL(19,0)` | a DECIMAL column reads back as a decimal; a `BIGINT` one comes back as the cell's raw double. Fifteen significant digits either way |
| `short`, `sbyte`, `byte` | `INTEGER` | a cell cannot hold a narrower number; INTEGER is the narrowest read back as an integer |
| `float` | `DOUBLE` | a cell holds a double either way |
| `Guid` | `CHAR(36)` | no GUID cell; the 36-character text is exact |

## Limits

- **A cell's number carries fifteen significant digits** - narrower than the double it travels as. A
  sixteen-digit integer comes back rounded (`4503599627370496` reads back `4503599627370500`) whatever column it
  went into: the limit is the cell's, not the column's.
- `Binary`, `VarBinary`, `Image` and `Variant` have no cell representation — keep bytes out of a workbook.
- A sheet with formulas or merged cells is **read-only**; a formula cell reads back its cached result.
- Excel has no date before 1900.
- A worksheet is listed with a trailing `$` (`TestTable$`), so match on the bare name when reading
  `Schema.TableNames`.
