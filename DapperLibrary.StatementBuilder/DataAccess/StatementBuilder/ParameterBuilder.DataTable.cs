using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using DapperLibrary.DbContexts;
using DapperLibrary.Internals.DataAccess.StatementBuilder;

namespace DapperLibrary.DataAccess.StatementBuilder
{
    public partial class ParameterBuilder
    {
        public ParameterBuilder(DapperContext database)
        {
            ParameterBuilderInternal = new ParameterBuilderInternal(database);
            _parameterBuilderInternal = new ParameterBuilderInternal(database);
        }

        internal ParameterBuilderInternal ParameterBuilderInternal { get; set; }

        public DbParameter[] MakeDeleteParameters(DataRow sourceDataRow, string[] columnsUsedInWhere)
        {
            var returnVal = ParameterBuilderInternal.MakeDeleteParametersInternal(sourceDataRow,
                columnsUsedInWhere);
            return returnVal;
        }

        public DbParameter[] MakeInsertParameters(int ignoreCounters, DataRow sourceDataRow,
            out WritableTuple<string, object>[] columnValues,
            params WritableTuple<string, object>[] otherFieldValues)
        {
            var returnVal = ParameterBuilderInternal.MakeInsertParametersInternal(ignoreCounters, sourceDataRow,
                otherFieldValues, out columnValues);
            return returnVal;
        }

        public DbParameter[] MakeInsertParameters(int ignoreCounters, DataRow sourceDataRow,
            out KeyValuePair<string, object>[] columnValues,
            params KeyValuePair<string, object>[] otherFieldValues)
        {
            var returnVal = ParameterBuilderInternal.MakeInsertParametersInternal(ignoreCounters, sourceDataRow,
                otherFieldValues, out columnValues);
            return returnVal;
        }

        public DbParameter[] MakeUpdateParameters(DataRow rowWithNewValues,
            DataRow rowWithOriginalValues, string[] columnsUsedInWhere)
        {
            var returnVal = ParameterBuilderInternal.MakeUpdateParametersInternal(rowWithNewValues,
                rowWithOriginalValues,
                columnsUsedInWhere);
            return returnVal;
        }
    }
}