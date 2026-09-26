using DapperLibrary.Isam.DbContexts;
using DapperLibrary.Model;

namespace DapperLibrary.Excel.DbContexts;

/// <summary>
/// The ISAM dialect with the workbook type map. The SQL is the same Jet SQL; what differs is that a cell
/// holds a string, a double, a bool or a date and nothing else.
/// </summary>
public class ExcelDatabaseModel : IsamDatabaseModel
{
    public override IDatabaseModelTypes Types { get; } = new ExcelDatabaseModelTypes();

    protected override IsamDatabaseModel CreateInstance()
    {
        return new ExcelDatabaseModel();
    }
}
