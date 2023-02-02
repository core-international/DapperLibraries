using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.Interfaces;
using DapperLibrary.Model.Tables;

namespace DapperLibrary.Internals.Merge;

internal class MergeHelperInternal : IMergeHelper
{
    private readonly DapperContext _database;
    private readonly DataTable _dataTable;

    public MergeHelperInternal(DapperContext database, DataTable dataTable)
    {
        _database = database;
        _dataTable = dataTable;
    }

    public MergeHelperInternal(DapperContext database, KeyValuePair<string, object?>[][] keyValues, string tableName)
    {
        _database = database;
        _dataTable = database.GetDataTable($"select * fro {database.EncloseInIdentifiers(tableName)} where 0=1");
        var table = (TableHavingRowsWithNullValue)_dataTable;
        _dataTable.TableName = tableName;
        for (var r = 0; r < keyValues.GetLength(0); r++)
        {
            table.Rows.Add(table.Table.NewRow());
            for (var c = 0; c < keyValues.GetLength(1); c++)
            {
                table[r, c] = keyValues[r][c];
            }
        }
    }

    public MergeHelperInternal(DapperContext database, DbDataReader dataReader, string tableName)
    {
        _database = database;
        _dataTable = new DataTable();
        _dataTable.Load(dataReader);
        _dataTable.TableName = tableName;
        dataReader.Close();
    }

    public int MergeDataTable(params string[] primaryKeys)
    {
        if (primaryKeys.Length > 0)
        {
            _dataTable.PrimaryKey = (
                from n in primaryKeys
                select _dataTable.Columns[n]).ToArray<DataColumn>();
        }

        _database.CreateDataTableIfNotExists(_dataTable);
        return Merge();
    }

    public int Merge()
    {
        var returnValue = 0;
        var table = (TableHavingRowsWithNullValue)_dataTable;
        var columnNames = table.ColumnNames.Select(c => _database.EncloseInIdentifiers(c)).ToArray();
        var primaryKeyNames = table.PrimaryKeyNames.Select(c => _database.EncloseInIdentifiers(c)).ToArray();
        var rowWithNullValues = table.RowWithNullValues.ToArray();
        var rowsWhere = new string[rowWithNullValues.Length];
        var rowWhereValues = new object?[rowWithNullValues.Length * primaryKeyNames.Length];
        for (int r = 0; r < rowWithNullValues.Length; r++)
        {
            int offset = r * primaryKeyNames.Length;
            string[] rowWhere = new string[primaryKeyNames.Length];
            for (int c = 0; c < primaryKeyNames.Length; c++)
            {
                rowWhere[c] = $"{primaryKeyNames[c]}={{{r * primaryKeyNames.Length + c}}}";
                rowWhereValues[offset + c] = table[r, table.PrimaryKeyNames[c]];
            }
            rowsWhere[r] = $"({string.Join(" and ", rowWhere)})";
        }

        var strings = columnNames.Select(s => _database.EncloseInIdentifiers(s)).ToArray();
        var dataTable = _database.GetDataTable(
            $"select {string.Join(", ", strings)} from {_database.EncloseInIdentifiers(_dataTable.TableName)} where {string.Join($" or ", rowsWhere)}", rowWhereValues!);
        dataTable.Merge(_dataTable);
        dataTable.TableName = _dataTable.TableName;
        returnValue = _database.SaveDataTable(dataTable);

        return returnValue;
    }
}