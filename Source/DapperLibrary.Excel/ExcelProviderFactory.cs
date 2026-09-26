using System;
using DapperLibrary.Excel.DbContexts;
using DapperLibrary.Isam;
using DapperLibrary.Model;

namespace DapperLibrary.Excel;

/// <summary>
/// The ISAM provider factory with the workbook dialect: the client factory, the data adapter and the row
/// events are the ISAM ones, because a workbook is opened by the same ADO.NET provider.
/// </summary>
public class ExcelProviderFactory : IsamProviderFactory
{
    public override Func<IDatabaseModel> CreateDatabaseModel { get; set; } = () => new ExcelDatabaseModel();
}
