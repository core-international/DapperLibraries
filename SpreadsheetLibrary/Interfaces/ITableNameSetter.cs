using System.Data;

namespace SpreadsheetLibrary.Interfaces;

public interface ITableNameSetter
{
    void SetTableNames(bool isCsv, DataSet dataSet);
}