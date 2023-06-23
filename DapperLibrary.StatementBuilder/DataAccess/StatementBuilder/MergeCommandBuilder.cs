using System;
using System.Collections.Generic;
using System.Data.Common;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces.DataAccess.StatementBuilder;

namespace DapperLibrary.DataAccess.StatementBuilder
{
    public partial class MergeCommandBuilder: IMergeCommandBuilder
    {
        private readonly DapperContext context;

        public string MakeDeleteStatementFromValues(WritableTuple<string, object>[] columnValues, string tableName,
            string sourceTableName, string[] columnsUsedInWhere,
            out DbParameter[] parameters, ref int offset)
        {
            parameters =
                new ParameterBuilder(context).MakeDeleteParameters(columnValues, columnsUsedInWhere);
            return CreateStatementHelper.CreateDeleteStatement(tableName, columnsUsedInWhere, ref offset);
        }

        public string MakeInsertStatementFromValues(ref WritableTuple<string, object>[] columnValues,
            WritableTuple<string, object>[] otherFieldValues, string tableName, int ignoreCounters, ref int offset,
            out DbParameter[] parameters, string where)
        {
            parameters =
                new ParameterBuilder(context).MakeInsertParameters(ignoreCounters, columnValues,
                    otherFieldValues);

            var makeInsertStatementFromValues = CreateStatementHelper.CreateInsertStatement(tableName, ref offset,
                ref columnValues, columnValues, ignoreCounters, where);
            return makeInsertStatementFromValues;
        }

        public string MakeUpdateStatementFromValues(string[] columnsUsedInWhere,
            object[] newValues, string[] primaryKeys,
            string[] columnNames,
            Dictionary<string, object> originalValues,
            string tableName, string sourceTableName,
            ref int offset,
            out DbParameter[] parameters)
        {
            parameters = new ParameterBuilder(context).MakeUpdateParameters(columnsUsedInWhere,
                newValues, columnNames, originalValues);
            return CreateStatementHelper.CreateUpdateStatement(tableName, primaryKeys, columnsUsedInWhere, ref offset);
        }
    }
}