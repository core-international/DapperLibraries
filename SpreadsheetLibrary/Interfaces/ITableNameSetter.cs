using System.Data;

namespace SpreadsheetLibrary;

public interface ITableNameSetter
{
    void SetTableNames(bool isCsv, DataSet? dataSet);
}