using System;
using System.Collections.Generic;
using System.Data.Common;
using DapperLibrary.Interfaces.DataAccess.StatementBuilder;
using DapperLibrary.Internals.DataAccess.StatementBuilder;

namespace DapperLibrary.DataAccess.StatementBuilder
{
    public partial class ParameterBuilder : IParameterBuilder
    {
        private readonly ParameterBuilderInternal _parameterBuilderInternal;

        public DbParameter[] MakeDeleteParameters(WritableTuple<string, object>[] columnValues,
            string[] columnsUsedInWhere)
        {
            var parameters = _parameterBuilderInternal.MakeDeleteParametersInternal(columnValues,
                columnsUsedInWhere);
            return parameters;
        }

        public DbParameter[] MakeInsertParameters(int ignoreCounters,
            WritableTuple<string, object>[] columnValues,
            WritableTuple<string, object>[] otherFieldValues)
        {
            var parameters = _parameterBuilderInternal.MakeInsertParametersInternal(ignoreCounters, columnValues,
                otherFieldValues);
            return parameters;
        }

        public DbParameter[] MakeUpdateParameters(WritableTuple<string, object>[] rowWithNewValues,
            WritableTuple<string, object>[] rowWithOriginalValues,
            string[] columnsUsedInWhere)
        {
            var returnVal = _parameterBuilderInternal.MakeUpdateParametersInternal(rowWithNewValues,
                rowWithOriginalValues,
                columnsUsedInWhere);
            return returnVal;
        }

        public DbParameter[] MakeUpdateParameters(string[] columnsUsedInWhere,
            object[] newValues,
            string[] columnNames, Dictionary<string, object> originalValues)
        {
            var parameters = _parameterBuilderInternal.MakeUpdateParametersInternal(columnsUsedInWhere,
                newValues, columnNames,
                originalValues);
            return parameters;
        }
    }
}