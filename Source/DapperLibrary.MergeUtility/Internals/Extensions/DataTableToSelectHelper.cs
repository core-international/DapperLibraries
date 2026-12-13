#if NET461
extern alias ms;
using DataColumn = ms::System.Data.DataColumn;
using DataTable = ms::System.Data.DataTable;
#else
using DataColumn = System.Data.DataColumn;
using DataTable = System.Data.DataTable;
#endif

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DapperLibrary.Base;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.Factory;
using DapperLibrary.Interfaces.Data;
using DapperLibrary.Internals.Extensions;
using DapperLibrary.Model;

namespace DapperLibrary.Extensions;

internal static class DataTableToSelectHelper
{
    public static (StringBuilder Statement, object[]? Values) FillWithData(this IDapperContext? database, DataTable? dataTable,
        bool selectIdentity, bool useIdentityInitializer,
        string[]? columnNames, bool noRows, bool useValues)
    {
        if (database == null)
        {
            database = DapperContextFactory.Instance.CreateDapperContext();
        }

        var returnValue = new StringBuilder();
        if (useIdentityInitializer)
        {
            selectIdentity = true;
        }

        var dataColumnCollection = dataTable?.Columns.Cast<DataColumn>().ToList()?? 
                                   new List<DataColumn>();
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

        object[]? values;
        if (useValues)
        {
            values = new object[columnCollection.Count * dataTable?.Rows.Count??0];
        }
        else
        {
            values = null;
        }

        for (var i = 0; i < dataTable?.Rows.Count; i++)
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
            string? emptyField;
            for (var j = 0; j < columnCollection.Count; j++)
            {
                if (useValues)
                {
                    emptyField = CreateStatement.AnonymousParameter;
                }
                else
                {
                    var value = dataTable.Rows[i][columnCollection[j].ColumnName];
                    emptyField = database?.MergeValueAsString(value);
                }

                if (noRows)
                {
#pragma warning disable CS8604
                    emptyField =
                        InitializeEmptyField(database, dataTable, j, selectIdentity, useIdentityInitializer);
#pragma warning restore CS8604
                    if (string.IsNullOrEmpty(emptyField))
                    {
                        continue;
                    }
                }

                returnValue.Append(i == 0
                    ? string.Format(" {0} {1}{2}{3}", emptyField, database?.DatabaseModel.BeginDelimiter,
                        columnCollection[j].ColumnName, database?.DatabaseModel.EndDelimiter)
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

        return (returnValue, values);
    }

    extension(IDapperContext context)
    {
        public string? GetStringValue(DataTable? dataTable, int j)
        {
            var value = dataTable?.Rows[0][j];
            if (value == DBNull.Value)
            {
                value = null;
            }

            var placeHolder = context.MergeValueAsString(value);
            return placeHolder;
        }

        public string? InitializeEmptyField(DataTable? dataTable, int j,
            bool selectIdentity,
            bool useIdentityInitializer)
        {
            if (dataTable?.Columns[j].AutoIncrement??false)
            {
                if (selectIdentity)
                {
                    if (!string.IsNullOrEmpty(context.DatabaseModel.IdentityInitializer) && 
                        useIdentityInitializer)
                    {
                        return context.DatabaseModel.IdentityInitializer;
                    }

                    return GetStringValue(context, dataTable, j);
                }

                return string.Empty;
            }

            return GetStringValue(context, dataTable, j);
        }
    }

    public static string DataTableToSelect(this IDapperContext database, ITableMetadata? schemaFromSelect,
        string firstPart, string? tableName, string? e, string tableToSelect)
    {
        return
            $@"{firstPart} FROM {database.DatabaseModel.EncloseInIdentifiers(tableName)} a LEFT JOIN ({tableToSelect} {e ?? string.Empty}) b 
                        ON {JoinWhereHelper.CreateJoin(database,
                            schemaFromSelect)} WHERE {JoinWhereHelper.CreateWhere(database, schemaFromSelect)}";
    }

    extension(IDapperContext context)
    {
        public (string Statement, object[]? Values) TableToSelect(ref ITableMetadata[]? schemaFromSelect,
            IToSelectUtility toSelectUtility, DataTable? dataTable, string? tableName, bool useParameters)
        {
            var dapperSchema = ((DapperContext)context).DapperSchema;
            schemaFromSelect ??= new ITableMetadata[]
            {
                new TableMetaData(dapperSchema.GetColumnNames(tableName).ToArray(),
                    dapperSchema.GetPrimaryKeyColumnNames(tableName).ToArray())
            };

            var (tableToSelect, values) = useParameters
                ? toSelectUtility.ToSelect(context, dapperSchema.GetPrimaryKeyColumnNames(
                    tableName).ToArray())
                : toSelectUtility.ToSelect(context, true, true,
                    dapperSchema.GetPrimaryKeyColumnNames(tableName).ToArray());
            return (tableToSelect??string.Empty, values);
        }
    }
}