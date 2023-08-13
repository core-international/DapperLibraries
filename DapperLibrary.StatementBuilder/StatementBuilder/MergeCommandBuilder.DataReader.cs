using System;
using System.Data.Common;
using DapperLibrary.DataAccess;
using DapperLibrary.DbContexts;

namespace DapperLibrary.StatementBuilder
{
    public partial class MergeCommandBuilder
    {
        public MergeCommandBuilder(IDapperContext database)
        {
            context = database;
            CreateStatementHelper = new DapperLibrary.StatementBuilder.CreateStatementHelper(context);
        }

        public string MakeDeleteStatementFromDataReader(DbDataReader sourceDataReader, string tableName,
            string sourceTableName, string[] columnsUsedInWhere,
            out DbParameter[] parameters)
        {
            parameters =
                new ParameterBuilder(context).MakeDeleteParameters(sourceDataReader, columnsUsedInWhere);
            var offset = 0;
            return CreateStatementHelper.CreateDeleteStatement(tableName, columnsUsedInWhere, ref offset);
        }

        public string MakeInsertStatementFromDataReader(DbDataReader sourceDataReader, string tableName,
            string sourceTableName, ref string insertSql,
            out DbParameter[] parameters, string where,
            params WritableTuple<string, object>[] otherFieldValues)
        {
            parameters =
                new ParameterBuilder(context).MakeInsertParameters(sourceDataReader, otherFieldValues);
            return CreateStatementHelper.CreateInsertStatement(sourceDataReader, tableName,
                ParameterNamesUtility.GetParameterNamesFromParameters(
                    parameters,0), where, otherFieldValues);
        }

        public string MakeUpdateStatementFromDataReader(DbDataReader sourceDataReader, string tableName,
            string sourceTableName, string[] columnsUsedInWhere,
            out DbParameter[] parameters)
        {
            parameters =
                new ParameterBuilder(context).MakeUpdateParameters(sourceDataReader, columnsUsedInWhere);
            return CreateStatementHelper.CreateUpdateStatement(sourceDataReader, tableName, columnsUsedInWhere,
                parameters);
        }
    }
}