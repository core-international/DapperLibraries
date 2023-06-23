using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace DapperLibrary.Interfaces.DataAccess.StatementBuilder
{
    public interface IParameterBuilder
    {
        DbParameter[] MakeDeleteParameters(DataRow sourceDataRow, string[] columnsUsedInWhere);

        DbParameter[] MakeDeleteParameters(WritableTuple<string, object>[] columnValues,
            string[] columnsUsedInWhere);

        DbParameter[] MakeDeleteParameters(DbDataReader sourceDataReader, string[] columnsUsedInWhere);

        DbParameter[] MakeInsertParameters(int ignoreCounters, DataRow sourceDataRow,
            out WritableTuple<string, object>[] columnValues,
            params WritableTuple<string, object>[] otherFieldValues);

        DbParameter[] MakeInsertParameters(int ignoreCounters, DataRow sourceDataRow,
            out KeyValuePair<string, object>[] columnValues,
            params KeyValuePair<string, object>[] otherFieldValues);

        DbParameter[] MakeInsertParameters(int ignoreCounters,
            WritableTuple<string, object>[] columnValues,
            WritableTuple<string, object>[] otherFieldValues);

        DbParameter[] MakeInsertParameters(DbDataReader sourceDataReader,
            params WritableTuple<string, object>[] otherFieldValues);

        DbParameter[] MakeUpdateParameters(DataRow rowWithNewValues,
            DataRow rowWithOriginalValues, string[] columnsUsedInWhere);

        DbParameter[] MakeUpdateParameters(WritableTuple<string, object>[] rowWithNewValues,
            WritableTuple<string, object>[] rowWithOriginalValues,
            string[] columnsUsedInWhere);

        DbParameter[] MakeUpdateParameters(string[] columnsUsedInWhere,
            object[] newValues,
            string[] columnNames, Dictionary<string, object> originalValues);

        DbParameter[] MakeUpdateParameters(DbDataReader sourceDataReader, string[] columnsUsedInWhere);
    }
}