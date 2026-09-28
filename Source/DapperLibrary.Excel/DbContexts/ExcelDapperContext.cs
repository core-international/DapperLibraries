using System;
using DapperLibrary.Configuration;
using DapperLibrary.Creation;
using DapperLibrary.Isam;
using DapperLibrary.Isam.DbContexts;
using Isam.Data.IsamClient;
using Isam.Data.IsamClient.Excel;
using Microsoft.Extensions.Configuration;

namespace DapperLibrary.Excel.DbContexts;

/// <summary>
/// An <see cref="IsamDapperContext" /> over an Excel workbook: the data source is an <c>.xls</c>/<c>.xlsx</c>
/// file, or a directory of them, and its tables are the worksheets (<c>Sheet1$</c>), ranges
/// (<c>Sheet1$A1:C10</c>) and named ranges.
/// </summary>
public class ExcelDapperContext : IsamDapperContext
{
    /// <summary>The ISAM name of an <c>.xlsx</c> workbook.</summary>
    public const string Excel12Xml = "Excel 12.0 Xml";

    /// <summary>The ISAM name of an <c>.xls</c> workbook.</summary>
    public const string Excel8 = "Excel 8.0";

    static ExcelDapperContext()
    {
        // The provider loads the Excel format by name the first time a connection asks for one, so this is
        // only the explicit form of what referencing the package already does - and it survives trimming.
        ExcelFormatRegistration.Register();
    }

    public ExcelDapperContext()
        : this(ConfiguredSettings)
    {
    }

    public ExcelDapperContext(DapperConnectionStringSettings? alias)
        : base(new ExcelProviderFactory(), alias)
    {
    }

    public ExcelDapperContext(IConfiguration? configuration = null)
        : base(new ExcelProviderFactory(), configuration)
    {
    }

    /// <summary>
    /// The connection string for a workbook.
    /// </summary>
    /// <param name="dataSource">The workbook file, or a directory of workbooks.</param>
    /// <param name="isamName">
    /// <see cref="Excel12Xml" /> for an <c>.xlsx</c>, <see cref="Excel8" /> for an <c>.xls</c>. Left out, it is
    /// inferred from the data source's extension, and <see cref="Excel12Xml" /> for a directory.
    /// </param>
    /// <param name="headerRow">Whether the first row holds the column names (<c>HDR</c>).</param>
    /// <param name="configure">Anything else to set on the connection string.</param>
    public static string ConnectionStringFor(string dataSource, string? isamName = null, bool headerRow = true,
        Action<IsamConnectionStringBuilder>? configure = null)
    {
        var name = isamName ?? (IsXls(dataSource) ? Excel8 : Excel12Xml);
        return IsamConnectionString.ForIsamName(dataSource, name + ";HDR=" + (headerRow ? "YES" : "NO"), configure);
    }

    /// <summary>A context over one workbook.</summary>
    public static ExcelDapperContext ForWorkbook(string workbookFile, string? isamName = null,
        bool headerRow = true, Action<IsamConnectionStringBuilder>? configure = null)
    {
        return new ExcelDapperContext(
            SettingsFor(ConnectionStringFor(workbookFile, isamName, headerRow, configure)));
    }

    /// <summary>A context over a directory of workbooks.</summary>
    public static ExcelDapperContext ForDirectory(string directory, string isamName = Excel12Xml,
        bool headerRow = true, Action<IsamConnectionStringBuilder>? configure = null)
    {
        return new ExcelDapperContext(
            SettingsFor(ConnectionStringFor(directory, isamName, headerRow, configure)));
    }

    /// <summary>Registers this context for <paramref name="dataSource" />.</summary>
    public static IContextCreator UseWorkbook(string dataSource, string? isamName = null, bool headerRow = true,
        Action<IsamConnectionStringBuilder>? configure = null)
    {
        return Use(ConnectionStringFor(dataSource, isamName, headerRow, configure), ProviderName);
    }

    private static bool IsXls(string dataSource)
    {
        return dataSource != null
               && dataSource.EndsWith(".xls", StringComparison.OrdinalIgnoreCase);
    }

    public new static IContextCreator Use() => Use(EnsureCreator());

    public new static IContextCreator Use(IContextCreator contextCreator) =>
        Register(contextCreator, settings => new ExcelDapperContext(settings));

    public new static IContextCreator Use(string connectionString, string providerName) =>
        Register(connectionString, providerName, settings => new ExcelDapperContext(settings));

    public new static IContextCreator UseOnce() => Once(Use());

    public new static IContextCreator UseOnce(IContextCreator contextCreator) => Once(Use(contextCreator));

    public new static IContextCreator UseOnce(string connectionString, string providerName) =>
        Once(Use(connectionString, providerName));
}
