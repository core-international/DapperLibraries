using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace DapperLibrary.DataAccess.StatementBuilder
{
    public partial class MergeCommandBuilder
    {
        private CreateStatementHelper CreateStatementHelper { get; }

        public string MakeDeleteStatementFromDataRow(DataRow sourceDataRow, string tableName,
            string[] columnsUsedInWhere,
            out DbParameter[] parameters, ref int offset)
        {
            parameters =
                new ParameterBuilder(context).MakeDeleteParameters(sourceDataRow, columnsUsedInWhere);
            return CreateStatementHelper.CreateDeleteStatement(tableName, columnsUsedInWhere, ref offset);
        }

        public string MakeInsertStatementFromDataRow(DataRow sourceDataRow, string tableName,
            ref int offset, out DbParameter[] parameters, int ignoreCounters,
            WritableTuple<string, object>[] otherFieldValues, string where)
        {
            parameters = new ParameterBuilder(context).MakeInsertParameters(ignoreCounters, sourceDataRow,
                out var columnValues, otherFieldValues);
            return CreateStatementHelper.CreateInsertStatement(sourceDataRow, tableName, ignoreCounters, ref offset,
                where);
        }

        public string MakeInsertStatementFromDataRow(DataRow sourceDataRow, string tableName,
            ref int offset, out DbParameter[] parameters, int ignoreCounters,
            KeyValuePair<string, object>[] otherFieldValues, string where)
        {
            parameters = new ParameterBuilder(context).MakeInsertParameters(ignoreCounters, sourceDataRow,
                out var columnValues, otherFieldValues);
            return CreateStatementHelper.CreateInsertStatement(sourceDataRow, tableName, ignoreCounters, ref offset,
                where);
        }

        public string MakeUpdateStatementFromDataRow(DataRow rowWithNewValues, DataRow rowWithOriginalValues,
            string tableName,
            string[] columnsUsedInWhere, ref int offset, out DbParameter[] parameters)
        {
            parameters = new ParameterBuilder(context).MakeUpdateParameters(rowWithNewValues,
                rowWithOriginalValues,
                columnsUsedInWhere);
            return CreateStatementHelper.CreateUpdateStatement(rowWithNewValues, tableName, columnsUsedInWhere,
                ref offset);
        }
    }
}