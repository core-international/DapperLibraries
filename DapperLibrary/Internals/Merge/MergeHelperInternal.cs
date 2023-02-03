using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.Extensions.Data.Manipulation;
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
        var dataTable = _database.ReadDataTableByPrimaryKeys(_dataTable);
        dataTable.Merge(_dataTable);
        dataTable.TableName = _dataTable.TableName;

        return _database.SaveDataTable(dataTable);
    }

}