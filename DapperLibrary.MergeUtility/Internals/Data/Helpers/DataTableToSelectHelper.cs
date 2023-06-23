using System;
using System.Data;
using System.Linq;
using System.Text;
using DapperLibrary.DbContexts;
using DapperLibrary.Internals.Base;
using DapperLibrary.Internals.Extensions;

namespace DapperLibrary.Internals.Data.Helpers;

internal static class DataTableToSelectHelper
{
    public static StringBuilder FillWithData(DataTable dataTable, DapperContext database,
        out object[] values,
        bool selectIdentity,
        bool useIdentityInitializer,
        string[] columnNames, bool noRows, bool useValues)
    {
        if (database == null)
        {
            database = DapperContext.CreateInstance();
        }

        var returnValue = new StringBuilder();
        if (useIdentityInitializer)
        {
            selectIdentity = true;
        }

        var dataColumnCollection = dataTable.Columns.Cast<DataColumn>().ToList();
        if (columnNames != null && columnNames.Length > 0)
        {
            columnNames = dataColumnCollection.Where(c =>
                    columnNames.Any(columnName =>
                        string.Compare(c.ColumnName, columnName, StringComparison.InvariantCultureIgnoreCase) == 0))
                .Select(c => c.ColumnName)
                .ToArray();
        }
        else
        {
            columnNames = dataColumnCollection.Select(c => c.ColumnName).ToArray();
        }

        var columnCollection = dataColumnCollection;
        if (!selectIdentity)
        {
            columnCollection = dataColumnCollection
                .Where(c => !c.AutoIncrement && (columnNames?.Contains(c.ColumnName) ?? true)).ToList();
        }

        if (useValues)
        {
            values = new object[columnCollection.Count * dataTable.Rows.Count];
        }
        else
        {
            values = null;
        }

        for (var i = 0; i < dataTable.Rows.Count; i++)
        {
            if (i == 0)
            {
                returnValue= new StringBuilder();
                returnValue.Append("SELECT ");
            }
            else
            {
                returnValue.Append(" UNION SELECT ");
            }

            var n = 0;
            string emptyField;
            for (var j = 0; j < columnCollection.Count; j++)
            {
                if (useValues)
                {
                    emptyField = CreateHelper.AnonymousParameter;
                }
                else
                {
                    var value = dataTable.Rows[i][columnCollection[j].ColumnName];
                    emptyField = database.ValueAsString(value);
                }

                if (noRows)
                {
                    emptyField =
                        InitializeEmptyField(dataTable, database, j, selectIdentity, useIdentityInitializer);
                    if (string.IsNullOrEmpty(emptyField))
                    {
                        continue;
                    }
                }

                returnValue.Append(i == 0
                    ? string.Format(" {0} {1}{2}{3}", emptyField, database!.DatabaseModel.BeginDelimiter,
                        columnCollection[j].ColumnName, database.DatabaseModel.EndDelimiter)
                    : emptyField);
                if (j < columnCollection.Count - 1)
                {
                    returnValue.Append(", ");
                }

                if (useValues)
                {
                    values[i * columnCollection.Count + j - n] = dataTable.Rows[i][columnCollection[j].ColumnName];
                }
            }
        }

        return returnValue;
    }

    public static string GetStringValue(DataTable dataTable, DapperContext database, int j)
    {
        string placeHolder;
        var value = dataTable.Rows[0][j];
        if (value == DBNull.Value)
        {
            value = null;
        }

        placeHolder = database.ValueAsString(value);
        return placeHolder;
    }

    public static string InitializeEmptyField(DataTable dataTable, DapperContext database, int j,
        bool selectIdentity,
        bool useIdentityInitializer)
    {
        if (dataTable.Columns[j].AutoIncrement)
        {
            if (selectIdentity)
            {
                if (!string.IsNullOrEmpty(database.DatabaseModel.IdentityInitializer) && useIdentityInitializer)
                {
                    return database.DatabaseModel.IdentityInitializer;
                }

                return GetStringValue(dataTable, database, j);
            }

            return string.Empty;
        }

        return GetStringValue(dataTable, database, j);
    }
}