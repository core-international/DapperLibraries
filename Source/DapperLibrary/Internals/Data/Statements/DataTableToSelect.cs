using System;
using System.Data;
using System.Linq;
using System.Text;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.Factory;

namespace DapperLibrary.Data.Statements;

internal static class DataTableToSelect
{
    public static StringBuilder GetSelectToFillWithData(DataTable? dataTable, IDapperContext? database,
        out object[]? values, bool selectIdentity, bool useIdentityInitializer,
        string?[]? columnNames, bool noRows, bool useValues)
    {
        database ??= DapperContextFactory.Instance.CreateDapperContext();

        var returnValue = new StringBuilder();
        if (useIdentityInitializer)
        {
            selectIdentity = true;
        }

        if (dataTable != null)
        {
            var dataColumnCollection = dataTable.Columns.Cast<DataColumn>().ToList();
            if (columnNames is { Length: > 0 })
            {
                columnNames = dataColumnCollection.Where(c =>
                        columnNames.Any(columnName =>
                            string.Compare(c.ColumnName, columnName, 
                                StringComparison.InvariantCultureIgnoreCase) == 0))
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
                    .Where(c => !c.AutoIncrement && columnNames.Contains(c.ColumnName)).ToList();
            }

            values = useValues ? new object[columnCollection.Count * dataTable.Rows.Count] : null;

            for (var i = 0; i < dataTable.Rows.Count; i++)
            {
                if (i == 0)
                {
                    returnValue = new StringBuilder();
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
                        emptyField = CreateConstants.AnonymousParameter;
                    }
                    else
                    {
                        var value = dataTable.Rows[i][columnCollection[j].ColumnName];
                        emptyField = database.ValueAsString(value);
                    }

                    if (noRows)
                    {
                        emptyField =
                            InitializeEmptyField(dataTable, database, j, selectIdentity, 
                                useIdentityInitializer);
                        if (string.IsNullOrEmpty(emptyField))
                        {
                            continue;
                        }
                    }

                    returnValue.Append(i == 0
                        ? string.Format(" {0} {1}", emptyField,
                            database?.DatabaseModel.EncloseInIdentifiers(columnCollection[j].ColumnName))
                        : emptyField);
                    if (j < columnCollection.Count - 1)
                    {
                        returnValue.Append(", ");
                    }

                    if (useValues && values != null)
                    {
                        values[i * columnCollection.Count + j - n] =
                            dataTable.Rows[i][columnCollection[j].ColumnName];
                    }
                }
            }
        }
        else
        {
            values = null;
        }

        return returnValue;
    }

    public static string GetStringValue(DataTable? dataTable, IDapperContext database, int j)
    {
        var value = dataTable?.Rows[0][j];
        if (value == DBNull.Value)
        {
            value = null;
        }

        var placeHolder = database.ValueAsString(value);
        return placeHolder;
    }

    public static string InitializeEmptyField(DataTable? dataTable, IDapperContext database, int j,
        bool selectIdentity, bool useIdentityInitializer)
    {
        if (dataTable != null && dataTable.Columns[j].AutoIncrement)
        {
            if (selectIdentity)
            {
                if (!string.IsNullOrEmpty(database.DatabaseModel.IdentityInitializer) && 
                    useIdentityInitializer)
                {
                    return database.DatabaseModel.IdentityInitializer ?? string.Empty;
                }

                return GetStringValue(dataTable, database, j);
            }

            return string.Empty;
        }

        return GetStringValue(dataTable, database, j);
    }
}