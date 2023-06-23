using System;
using System.Data.Common;

namespace DapperLibrary.DataAccess.StatementBuilder
{
    public partial class ParameterBuilder
    {
        public DbParameter[] MakeDeleteParameters(DbDataReader sourceDataReader, string[] columnsUsedInWhere)
        {
            var parameters = ParameterBuilderInternal.MakeDeleteParametersInternal(sourceDataReader,
                columnsUsedInWhere);
            return parameters;
        }

        public DbParameter[] MakeInsertParameters(DbDataReader sourceDataReader,
            params WritableTuple<string, object>[] otherFieldValues)
        {
            var parameters = ParameterBuilderInternal.MakeInsertParametersInternal(sourceDataReader,
                otherFieldValues);
            return parameters;
        }

        public DbParameter[] MakeUpdateParameters(DbDataReader sourceDataReader, string[] columnsUsedInWhere)
        {
            var parameters = ParameterBuilderInternal.MakeUpdateParametersInternal(sourceDataReader,
                columnsUsedInWhere);
            return parameters;
        }
    }
}