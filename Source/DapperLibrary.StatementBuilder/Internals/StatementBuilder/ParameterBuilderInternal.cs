using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using DapperLibrary.DbContexts;

namespace DapperLibrary.StatementBuilder
{
    internal class ParameterBuilderInternal
    {
        private readonly IDapperContext _context;

        public ParameterBuilderInternal(IDapperContext context)
        {
            _context = context;
        }

        internal DbParameter[] MakeDeleteParametersInternal(WritableTuple<string, object>[] columnValues,
            string[] columnsUsedInWhere)
        {
            var parameters = new DbParameter[columnsUsedInWhere.Length];
            for (var i = 0; i < columnsUsedInWhere.Length; i++)
            {
                var j = 0;
                var n = columnValues.Length;
                do
                {
                    if (columnValues[i].Item1.ToLower() == columnsUsedInWhere[j].ToLower())
                    {
                        parameters[i] =
                            ((DapperContext)_context).ParameterUtility.GetParameter(
                                columnValues[i].Item1,
                                columnValues[i].Item2);
                        parameters[i].SourceVersion = DataRowVersion.Original;
                        break;
                    }

                    j++;
                } while (j < n);
            }

            return parameters;
        }

        internal DbParameter[] MakeDeleteParametersInternal(DbDataReader sourceDataReader,
            string[] columnsUsedInWhere)
        {
            var values = new object[sourceDataReader.FieldCount];
            var parameters = new DbParameter[columnsUsedInWhere.Length];
            for (var i = 0; i < sourceDataReader.FieldCount; i++)
            {
                values[i] = sourceDataReader[i];
            }

            for (var i = 0; i < parameters.Length; i++)
            {
                parameters[i] =
                    ((DapperContext)_context).ParameterUtility.GetParameter(
                        columnsUsedInWhere[i], 
                        sourceDataReader[columnsUsedInWhere[i]]);
                parameters[i].SourceVersion = DataRowVersion.Original;
            }

            return parameters;
        }

        internal DbParameter[] MakeDeleteParametersInternal(DataRow sourceDataRow, string[] columnsUsedInWhere)
        {
            var tableColumnsCount = sourceDataRow.Table.Columns.Count;
            var columnNames = columnsUsedInWhere;
            var columnValues = new WritableTuple<string, object>[tableColumnsCount];
            for (var i = 0; i < columnNames.Length; i++)
            {
                {
                    columnValues[i] = new WritableTuple<string, object>(columnNames[i],
                        sourceDataRow[i]);
                }
            }

            var returnVal = MakeDeleteParametersInternal(columnValues, columnsUsedInWhere);
            return returnVal;
        }

        internal KeyValuePair<string, object>[] MakeInsertKeyValuePairs(DataRow sourceDataRow)
        {
            var columnsCount = sourceDataRow.Table.Columns.Count;
            var columnValues = new KeyValuePair<string, object>[columnsCount];
            for (var i = 0; i < sourceDataRow.Table.Columns.Count; i++)
            {
                columnValues[i] =
                    new KeyValuePair<string, object>(sourceDataRow.Table.Columns[i].ColumnName, 
                        sourceDataRow[i]);
            }

            return columnValues;
        }

        internal DbParameter[] MakeInsertParametersInternal(int ignoreCounters,
            WritableTuple<string, object>[] columnValues,
            WritableTuple<string, object>[] otherFieldValues)
        {
            var columnsCount = columnValues.Length;
            if (otherFieldValues == null)
            {
                otherFieldValues = new WritableTuple<string, object>[0];
            }

            var length = otherFieldValues.Length;
            var parameters = new DbParameter[columnsCount + length -
                                             (ignoreCounters >= 0 && ignoreCounters != int.MaxValue ? 1 : 0)];
            var ii = 0;
            var parameterUtility = ((DapperContext)_context).ParameterUtility;
            for (var i = 0; i < columnsCount; i++)
            {
                if (i == ignoreCounters)
                {
                    ii++;
                    continue;
                }

                parameters[i - ii] =
                    parameterUtility.GetParameter(
                        columnValues[i].Item1, default,
                        columnValues[i].Item2);
                parameters[i].SourceVersion = DataRowVersion.Proposed;
            }

            for (var i = 0; i < length; i++)
            {
                if (i == ignoreCounters)
                {
                    ii++;
                    continue;
                }

                parameters[columnsCount + i - ii] = parameterUtility
                    .GetParameter(
                        otherFieldValues[i].Item1,
                        default,
                        otherFieldValues[i].Item2);
                parameters[i].SourceVersion = DataRowVersion.Proposed;
            }

            for (var i = 0; i <= parameters.Length - 1; i++)
            {
                if (parameters[i].Value != null && parameters[i].Value.GetType() == typeof(SelectDefinition))
                {
                    parameters[i].Value =
                        _context.Operations.GetScalar<object>(
                            ((SelectDefinition) parameters[i].Value).SqlSelect);
                    parameters[i].SourceVersion = DataRowVersion.Proposed;
                }
            }

            return parameters;
        }

        internal DbParameter[] MakeInsertParametersInternal(int ignoreCounters,
            KeyValuePair<string, object>[] columnValues,
            KeyValuePair<string, object>[] otherFieldValues)
        {
            var columnsCount = columnValues.Length;
            if (otherFieldValues == null)
            {
                otherFieldValues = new KeyValuePair<string, object>[0];
            }

            var length = otherFieldValues.Length;
            var parameters = new DbParameter[columnsCount + length - (ignoreCounters >= 0 ? 1 : 0)];
            var ii = 0;
            var parameterUtility = ((DapperContext)_context).ParameterUtility;
            for (var i = 0; i < columnsCount; i++)
            {
                if (i == ignoreCounters)
                {
                    ii++;
                    continue;
                }

                parameters[i - ii] =
                    parameterUtility.GetParameter(
                        columnValues[i].Key, default,
                        columnValues[i].Value);
                parameters[i - ii].SourceVersion = DataRowVersion.Proposed;
            }

            for (var i = 0; i < length; i++)
            {
                if (i == ignoreCounters)
                {
                    ii++;
                    continue;
                }

                parameters[columnsCount + i - ii] = parameterUtility
                    .GetParameter(
                        otherFieldValues[i].Key,
                        default,
                        otherFieldValues[i].Value);
                parameters[columnsCount + i - ii].SourceVersion = DataRowVersion.Proposed;
            }

            for (var i = 0; i <= parameters.Length - 1; i++)
            {
                if (parameters[i].Value != null && parameters[i].Value.GetType() == typeof(SelectDefinition))
                {
                    parameters[i].Value =
                        _context.Operations.GetScalar<object>(
                            ((SelectDefinition) parameters[i].Value).SqlSelect);
                }
            }

            return parameters;
        }

        internal DbParameter[] MakeInsertParametersInternal(DbDataReader sourceDataReader,
            WritableTuple<string, object>[] otherFieldValues)
        {
            var parameters = new DbParameter[sourceDataReader.FieldCount + otherFieldValues.Length];
            var parameterUtility = ((DapperContext)_context).ParameterUtility;
            for (var i = 0; i < sourceDataReader.FieldCount; i++)
            {
                parameters[i] =
                    parameterUtility.GetParameter(
                        sourceDataReader.GetName(i),
                        default,
                        sourceDataReader[i]);
                parameters[i].SourceVersion = DataRowVersion.Proposed;
            }

            for (var i = 0; i < otherFieldValues.Length; i++)
            {
                parameters[sourceDataReader.FieldCount + i] =
                    parameterUtility.GetParameter(
                        otherFieldValues[i].Item1,
                        default,
                        otherFieldValues[i].Item2);
                parameters[sourceDataReader.FieldCount + i].SourceVersion = DataRowVersion.Proposed;
            }

            for (var i = 0; i <= parameters.Length - 1; i++)
            {
                if (parameters[i].Value != null && parameters[i].Value.GetType() == typeof(SelectDefinition))
                {
                    parameters[i].Value =
                        _context.Operations.GetScalar<object>(
                            ((SelectDefinition) parameters[i].Value).SqlSelect);
                    parameters[i].SourceVersion = DataRowVersion.Proposed;
                }
            }

            return parameters;
        }

        internal DbParameter[] MakeInsertParametersInternal(int ignoreCounters, DataRow sourceDataRow,
            WritableTuple<string, object>[] otherFieldValues, out WritableTuple<string, object>[] columnValues)
        {
            columnValues = MakeInsertWritableTuples(sourceDataRow);

            var returnVal = MakeInsertParametersInternal(ignoreCounters, columnValues, 
                otherFieldValues);
            return returnVal;
        }

        internal DbParameter[] MakeInsertParametersInternal(int ignoreCounters, DataRow sourceDataRow,
            KeyValuePair<string, object>[] otherFieldValues, out KeyValuePair<string, object>[] columnValues)
        {
            columnValues = MakeInsertKeyValuePairs(sourceDataRow);

            var returnVal = MakeInsertParametersInternal(ignoreCounters, columnValues, 
                otherFieldValues);
            return returnVal;
        }

        internal WritableTuple<string, object>[] MakeInsertWritableTuples(DataRow sourceDataRow)
        {
            var columnsCount = sourceDataRow.Table.Columns.Count;
            var columnValues = new WritableTuple<string, object>[columnsCount];
            for (var i = 0; i < sourceDataRow.Table.Columns.Count; i++)
            {
                columnValues[i] =
                    new WritableTuple<string, object>(sourceDataRow.Table.Columns[i].ColumnName, 
                        sourceDataRow[i]);
            }

            return columnValues;
        }

        internal DbParameter[] MakeUpdateParametersInternal(string[] columnsUsedInWhere, object[] newValues,
            string[] columnNames, Dictionary<string, object> originalValues)
        {
            var parameters = new DbParameter[newValues.Length + columnsUsedInWhere.Length];
            var parameterUtility = ((DapperContext)_context).ParameterUtility;
            for (var i = 0; i < newValues.Length; i++)
            {
                parameters[i] =
                    parameterUtility.GetParameter("New",
                        columnNames[i], 
                        default,
                        newValues[i]);
                parameters[i].SourceVersion = DataRowVersion.Proposed;
            }

            for (var i = 0; i < columnsUsedInWhere.Length; i++)
            {
                parameters[i + newValues.Length] =
                    parameterUtility.GetParameter(
                        columnsUsedInWhere[i], 
                        originalValues[columnsUsedInWhere[i]]);
                parameters[i + newValues.Length].SourceVersion = DataRowVersion.Original;
            }

            return parameters;
        }

        internal DbParameter[] MakeUpdateParametersInternal(WritableTuple<string, object>[] rowWithNewValues,
            WritableTuple<string, object>[] rowWithOriginalValues, string[] columnsUsedInWhere)
        {
            var newValuesColumnsCount = rowWithNewValues.Length;
            var newValues = new object[newValuesColumnsCount];
            var columnNames = new string[newValuesColumnsCount];
            for (var i = 0; i < newValuesColumnsCount; i++)
            {
                newValues[i] = rowWithNewValues[i];
                columnNames[i] = rowWithNewValues[i].Item1;
            }

            var originalValues = new Dictionary<string, object>();
            foreach (var key in columnsUsedInWhere)
            {
                int ind;
                for (ind = 0; ind < rowWithOriginalValues.Length; ind++)
                {
                    if (rowWithOriginalValues[ind].Item1.ToLower() == key)
                    {
                        break;
                    }
                }

                originalValues.Add(key, rowWithOriginalValues[ind]);
            }

            var returnVal = MakeUpdateParametersInternal(columnsUsedInWhere, newValues, 
                columnNames, originalValues);
            return returnVal;
        }

        internal DbParameter[] MakeUpdateParametersInternal(DbDataReader sourceDataReader,
            string[] columnsUsedInWhere)
        {
            var values = new object[sourceDataReader.FieldCount];
            var parameters = new DbParameter[sourceDataReader.FieldCount + columnsUsedInWhere.Length];
            var parameterUtility = ((DapperContext)_context).ParameterUtility;
            for (var i = 0; i < sourceDataReader.FieldCount; i++)
            {
                values[i] = sourceDataReader[i];
                parameters[i] =
                    parameterUtility.GetParameter("New",
                        sourceDataReader.GetName(i),
                        default,
                        values[i]);
                parameters[i].SourceVersion = DataRowVersion.Proposed;
            }

            for (var i = 0; i < columnsUsedInWhere.Length; i++)
            {
                parameters[i + sourceDataReader.FieldCount] =
                    parameterUtility.GetParameter(
                        columnsUsedInWhere[i],
                        sourceDataReader[
                            columnsUsedInWhere[i]]);
                parameters[i + sourceDataReader.FieldCount].SourceVersion = DataRowVersion.Original;
            }

            return parameters;
        }

        internal DbParameter[] MakeUpdateParametersInternal(DataRow rowWithNewValues,
            DataRow rowWithOriginalValues, string[] columnsUsedInWhere)
        {
            var newValuesColumnsCount = rowWithNewValues.Table.Columns.Count;
            var newValues = new object[newValuesColumnsCount];
            var columnNames = new string[newValuesColumnsCount];
            for (var i = 0; i < newValuesColumnsCount; i++)
            {
                newValues[i] = rowWithNewValues[i];
                columnNames[i] = rowWithNewValues.Table.Columns[i].ColumnName;
            }

            var originalValues = new Dictionary<string, object>();
            for (var i = 0; i < columnsUsedInWhere.Length; i++)
            {
                var key = columnsUsedInWhere[i];
                originalValues.Add(key, rowWithOriginalValues[key]);
            }

            var returnVal = MakeUpdateParametersInternal(columnsUsedInWhere, newValues, 
                columnNames, originalValues);
            return returnVal;
        }
    }
}