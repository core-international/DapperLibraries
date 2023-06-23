using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace DapperLibrary.Interfaces.DataAccess.StatementBuilder
{
    public interface IMergeCommandBuilder
    {
        string MakeDeleteStatementFromDataReader(DbDataReader sourceDataReader, string tableName,
            string sourceTableName, string[] columnsUsedInWhere,
            out DbParameter[] parameters);

        string MakeInsertStatementFromDataReader(DbDataReader sourceDataReader, string tableName,
            string sourceTableName, ref string insertSql,
            out DbParameter[] parameters, string where,
            params WritableTuple<string, object>[] otherFieldValues);

        string MakeUpdateStatementFromDataReader(DbDataReader sourceDataReader, string tableName,
            string sourceTableName, string[] columnsUsedInWhere,
            out DbParameter[] parameters);

        string MakeDeleteStatementFromDataRow(DataRow sourceDataRow, string tableName,
            string[] columnsUsedInWhere,
            out DbParameter[] parameters, ref int offset);

        string MakeInsertStatementFromDataRow(DataRow sourceDataRow, string tableName,
            ref int offset, out DbParameter[] parameters, int ignoreCounters,
            WritableTuple<string, object>[] otherFieldValues, string where);

        string MakeInsertStatementFromDataRow(DataRow sourceDataRow, string tableName,
            ref int offset, out DbParameter[] parameters, int ignoreCounters,
            KeyValuePair<string, object>[] otherFieldValues, string where);

        string MakeUpdateStatementFromDataRow(DataRow rowWithNewValues, DataRow rowWithOriginalValues,
            string tableName,
            string[] columnsUsedInWhere, ref int offset, out DbParameter[] parameters);

        string MakeDeleteStatementFromValues(WritableTuple<string, object>[] columnValues, string tableName,
            string sourceTableName, string[] columnsUsedInWhere,
            out DbParameter[] parameters, ref int offset);

        string MakeInsertStatementFromValues(ref WritableTuple<string, object>[] columnValues,
            WritableTuple<string, object>[] otherFieldValues, string tableName, int ignoreCounters, ref int offset,
            out DbParameter[] parameters, string where);

        string MakeUpdateStatementFromValues(string[] columnsUsedInWhere,
            object[] newValues, string[] primaryKeys,
            string[] columnNames,
            Dictionary<string, object> originalValues,
            string tableName, string sourceTableName,
            ref int offset,
            out DbParameter[] parameters);
    }
}