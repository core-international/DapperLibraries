using System;
using System.Data.Common;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces.DataAccess.StatementBuilder;
using DapperLibrary.Internals.DataAccess;

namespace DapperLibrary.DataAccess.StatementBuilder
{
    public partial class MergeCommandBuilder : IMergeCommandBuilder
    {
        public MergeCommandBuilder(DapperContext database)
        {
            context = database;
            CreateStatementHelper = new CreateStatementHelper(context);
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