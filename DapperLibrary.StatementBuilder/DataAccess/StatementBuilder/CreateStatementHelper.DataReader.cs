using System;
using System.Data.Common;
using DapperLibrary.Internals.DataAccess.StatementBuilder;

namespace DapperLibrary.DataAccess.StatementBuilder
{
    public partial class CreateStatementHelper
    {
        public string CreateInsertStatement(DbDataReader sourceDataReader, string tableName, string where,
            params WritableTuple<string, object>[] otherFieldValues)
        {
            return CreateInsertStatement(sourceDataReader, tableName, null, where, otherFieldValues);
        }

        public string CreateInsertStatement(DbDataReader sourceDataReader, string tableName, string[] columnNames,
            string where,
            params WritableTuple<string, object>[] otherFieldValues)
        {
            var insertSql = new CreateStatementHelperInternal(context).CreateInsertStatementInternal(
                sourceDataReader, tableName,
                ref columnNames,
                otherFieldValues, where);
            return insertSql;
        }

        public string CreateUpdateStatement(DbDataReader sourceDataReader, string tableName,
            string[] columnsUsedInWhere, DbParameter[] parameters)
        {
            var returnVal = new CreateStatementHelperInternal(context).CreateUpdateStatementInternal(
                sourceDataReader, tableName,
                columnsUsedInWhere,
                parameters);
            return returnVal;
        }
    }
}