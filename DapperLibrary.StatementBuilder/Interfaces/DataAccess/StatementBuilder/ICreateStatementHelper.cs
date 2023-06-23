using System;
using System.Data;
using System.Data.Common;
using DapperLibrary.Models;

namespace DapperLibrary.Interfaces.DataAccess.StatementBuilder
{
    public interface ICreateStatementHelper
    {
        string CreateDeleteStatement(DataTable tableToDeleteFrom, string[] columnsUsedInWhere);
        string CreateDeleteStatement(DataTable tableToDeleteFrom);
        string CreateDeleteStatement(string tableName, ref int offset);
        string CreateDeleteStatement(string tableName, string[] columnsUsedInWhere, ref int offset);

        string CreateInsertStatement(DataRow sourceDataRow, string tableName, int ignoreCounters, ref int offset,
            string where);

        string CreateInsertStatement(DataRow sourceDataRow, string tableName,
            WritableTuple<string, object>[] columnNames, bool ignoreCounters, ref int offset, string where);

        string CreateInsertStatement(string tableName, ref int offset,
            ref WritableTuple<string, object>[] columnValues,
            WritableTuple<string, object>[] sourceDataRowColumnNames, int ignoreCounters, string where);

        string CreateInsertStatement(DbDataReader sourceDataReader, string tableName, string where,
            params WritableTuple<string, object>[] otherFieldValues);

        string CreateInsertStatement(DbDataReader sourceDataReader, string tableName, string[] columnNames,
            string where,
            params WritableTuple<string, object>[] otherFieldValues);

        string CreateUpdateStatement(DataRow sourceDataRow, string tableName, string[] primaryKeys,
            ref int offset);

        string CreateUpdateStatement(string tableName, string[] primaryKeys,
            string[] sourceDataRowTableColumnNames, ref int offset);

        string CreateUpdateStatement(DbDataReader sourceDataReader, string tableName,
            string[] columnsUsedInWhere, DbParameter[] parameters);

        string ArrangeInsertForCounters(string tableName, out string insertSql, bool onOff);

        string CreateSelectStatement(string tableName,
            string[] columnsUsedInWhere, ref int initialOffset);

        string CreateSelectStatement(string tableName,
            string[] columnsUsedInWhere, Operators[] operators, ref int initialOffset);

        string CreateSelectStatement(string tableName, string[] columnsInSelectList,
            string[] columnsUsedInWhere, Operators[] operators, ref int initialOffset);
    }
}