using System.ComponentModel;
using System.Data;
using System.Data.Common;

namespace DapperLibrary.Internals.Model;

internal class ProcessRowBeforeSaveEventArgs : CancelEventArgs
{
    public ProcessRowBeforeSaveEventArgs(ProcessRowBeforeSaveEventArgs e)
    {
        RowWithNewValues = e.RowWithNewValues;
        FieldValues = e.FieldValues;
        TableName = e.TableName;
        CommandType = e.CommandType;
        RowIndex = e.RowIndex;
        PrimaryKeys = e.PrimaryKeys;
    }

    public ProcessRowBeforeSaveEventArgs(DataRow rowWithNewValues, DbParameter[] fieldValues, string tableName,
        DmlCommandType commandType, int rowIndex, string[] primaryKeys)
    {
        RowWithNewValues = rowWithNewValues;
        FieldValues = fieldValues;
        TableName = tableName;
        CommandType = commandType;
        RowIndex = rowIndex;
        PrimaryKeys = primaryKeys;
    }

    public DataRow RowWithNewValues { get; set; }

    public DbParameter[] FieldValues { get; set; }

    public string TableName { get; set; }

    public DmlCommandType CommandType { get; set; }

    public int RowIndex { get; set; }

    public string[] PrimaryKeys { get; set; }
}