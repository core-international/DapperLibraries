using System.Collections.Generic;
using DapperLibrary;
using DapperLibrary.Model;
using DapperLibrary.Tables;

#pragma warning disable IDE0130
namespace System.Data;
#pragma warning restore IDE0130

public static class DataTableExtension
{
    extension(DataTable table)
    {
        public DataTable Sort(params (string ColumnName, SortDirection Direction)[] columnsToSort)
        {
            return DataTableExtensionInternal.Sort(table, columnsToSort);
        }

        public DataTable Sort(params string[] columnsToSort)
        {
            return DataTableExtensionInternal.Sort(table, columnsToSort);
        }

        public DataTable SortDescending(params string[] columnsToSort)
        {
            return DataTableExtensionInternal.SortDescending(table, columnsToSort);
        }

        public void RemoveRowsByDuplicateColumnValues(params string[] columnNames)
        {
            DataTableExtensionInternal.RemoveRowsByDuplicateColumnValues(table, columnNames);
        }

        public DataTable CloneWithName()
        {
            return DataTableExtensionInternal.CloneWithName(table);
        }

        public IEnumerable<DataRow> GetRowsInState(DataRowState dataRowState)
        {
            return DataTableExtensionInternal.GetRowsInState(table, dataRowState);
        }

        public void LoadTableAsInsert(IDataReader dataReader)
        {
            DataTableExtensionInternal.LoadTableAsInsert(table, dataReader);
        }

        public void MarkRowsAsDeleted()
        {
            DataTableExtensionInternal.MarkRowsAsDeleted(table);
        }

        public void MarkRowsAsInserted()
        {
            DataTableExtensionInternal.MarkRowsAsInserted(table);
        }

        public void PatchBoolColumns(DataColumnCollection columns)
        {
            DataTableExtensionInternal.PatchBoolColumns(table, columns);
        }

        public void PutNullOnEmptyValue()
        {
            DataTableExtensionInternal.PutNullOnEmptyValue(table);
        }

        public void RemoveEmptyColumns()
        {
            DataTableExtensionInternal.RemoveEmptyColumns(table);
        }

        public void SetPrimaryKey(params string[] primaryKey)
        {
            DataTableExtensionInternal.SetPrimaryKey(table, primaryKey);
        }

        public IDataReader ToDataReader()
        {
            return DataTableExtensionInternal.ToDataReader(table);
        }

        public string ToSelect(IDatabaseModel databaseModel, string where = "0=1", params object?[] values)
        {
            return DataTableExtensionInternal.ToSelect(table, databaseModel, where, values);
        }

        public DataSet ToDataSet()
        {
            return DataTableExtensionInternal.ToDataSet(table);
        }

        public string GetTableName()
        {
            return string.IsNullOrEmpty(table.TableName) ? "Sheet" : table.TableName;
        }
    }
}