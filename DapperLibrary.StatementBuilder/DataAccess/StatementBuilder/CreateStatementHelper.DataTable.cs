using System;
using System.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Internals.DataAccess.StatementBuilder;

namespace DapperLibrary.DataAccess.StatementBuilder
{
    public partial class CreateStatementHelper
    {
        private readonly DapperContext context;

        public string CreateDeleteStatement(DataTable tableToDeleteFrom, string[] columnsUsedInWhere)
        {
            var tableToDeleteFromColumnsCount = tableToDeleteFrom.Columns.Count;
            var tableToDeleteFromTableName = tableToDeleteFrom.TableName;
            var tableContainingNamesColumnNames = new string[tableToDeleteFrom.Columns.Count];
            for (var i = 0; i < tableToDeleteFrom.Columns.Count; i++)
            {
                tableContainingNamesColumnNames[i] = tableToDeleteFrom.Columns[i].ColumnName;
            }

            return new CreateStatementHelperInternal(context).CreateDeleteStatementInternal(
                ref columnsUsedInWhere,
                tableToDeleteFromColumnsCount,
                tableToDeleteFromTableName,
                tableContainingNamesColumnNames);
        }

        public string CreateDeleteStatement(DataTable tableToDeleteFrom)
        {
            return CreateDeleteStatement(tableToDeleteFrom, null);
        }

        public string CreateInsertStatement(DataRow sourceDataRow, string tableName, int ignoreCounters, ref int offset,
            string where)
        {
            return CreateInsertStatement(sourceDataRow, tableName, null, ignoreCounters >= 0, ref offset, where);
        }

        public string CreateInsertStatement(DataRow sourceDataRow, string tableName,
            WritableTuple<string, object>[] columnNames, bool ignoreCounters, ref int offset, string where)
        {
            var sourceDataRowColumnNames =
                new WritableTuple<string, object>[sourceDataRow.Table.Columns.Count];
            var ignoreIndex = -1;
            for (var i = 0; i < sourceDataRow.Table.Columns.Count; i++)
            {
                sourceDataRowColumnNames[i] =
                    new WritableTuple<string, object>(sourceDataRow.Table.Columns[i].ColumnName, null);
                if (sourceDataRow.Table.Columns[i].AutoIncrementStep != 0 && ignoreCounters)
                {
                    ignoreIndex = i;
                }
            }

            return CreateInsertStatement(tableName, ref offset, ref columnNames, sourceDataRowColumnNames,
                ignoreIndex, where);
        }

        public string CreateUpdateStatement(DataRow sourceDataRow, string tableName, string[] primaryKeys,
            ref int offset)
        {
            var sourceDataRowTableColumnNames =
                new string[sourceDataRow.Table.Columns.Count];
            for (var i = 0; i < sourceDataRow.Table.Columns.Count; i++)
            {
                sourceDataRowTableColumnNames[i] = sourceDataRow.Table.Columns[i].ColumnName;
            }

            return CreateUpdateStatement(tableName, primaryKeys, sourceDataRowTableColumnNames, ref offset);
        }
    }
}