using System;
using System.Data.Common;
using DapperLibrary.DataAccess;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Data;

namespace DapperLibrary.StatementBuilder
{
    internal class CreateStatementHelperInternal
    {
        private readonly IDapperContext _context;

        public CreateStatementHelperInternal(IDapperContext context)
        {
            _context = context;
        }

        internal string ArrangeInsertForCountersInternal(string tableName, bool onOff)
        {
            string insertSql;
            if (((DapperContext)_context).Factory.ProviderTypeNamespace != null && 
                ((DapperContext)_context).Factory.ProviderTypeNamespace.EndsWith($".{StandardProviders.SqlClient}"))
            {
                var off = onOff ? "ON" : "OFF";
                insertSql =
                    $"; IF (SELECT IDENT_CURRENT('{tableName}') )> 0 BEGIN SET IDENTITY_INSERT {tableName} {off} END; ";
            }
            else
            {
                insertSql = string.Empty;
            }

            return insertSql;
        }

        internal string CreateDeleteStatementInternal(ref string[] columnsUsedInWhere,
            int tableToDeleteFromColumnsCount,
            string tableToDeleteFromTableName,
            string[] tableContainingNamesColumnNames)
        {
            if (columnsUsedInWhere == null)
            {
                columnsUsedInWhere = ColumnNamesExtractor.Instance.ExtractDefaultColumnNames(
                    tableContainingNamesColumnNames);
            }

            var beginDelimiter = _context.DatabaseModel.BeginDelimiter;
            var endDelimiter = _context.DatabaseModel.EndDelimiter;
            var initialOffset = 0;
            return
                $"DELETE FROM {beginDelimiter}{tableToDeleteFromTableName}{endDelimiter} WHERE {new WhereBuilderInternal(_context).MakePrimaryKeysWhere(columnsUsedInWhere, ref initialOffset)}";
        }

        internal string CreateDeleteStatementInternal(string tableName, string[] columnsUsedInWhere, 
            ref int offset)
        {
            var beginDelimiter = _context.DatabaseModel.BeginDelimiter;
            var endDelimiter = _context.DatabaseModel.EndDelimiter;
            var deleteSql = $"DELETE FROM {beginDelimiter}{tableName}{endDelimiter}";
            string returnVal;
            if (columnsUsedInWhere != null && columnsUsedInWhere.Length <= 0)
            {
                returnVal = deleteSql;
            }
            else
            {
                returnVal =
                    $"{deleteSql} WHERE {new WhereBuilderInternal(_context).MakePrimaryKeysWhere(columnsUsedInWhere, ref offset)}";
            }

            return returnVal;
        }

        internal string CreateInsertStatementInternal(string tableName,
            ref int offset,
            ref WritableTuple<string, object>[] columnValues,
            WritableTuple<string, object>[] sourceDataRowColumnNames, int ignoreCounters, string where)
        {
            var sourceDataRowTableColumnsCount = sourceDataRowColumnNames.Length;
            columnValues = GetColumnValues(columnValues, sourceDataRowColumnNames, 
                sourceDataRowTableColumnsCount);
            var insertSql =
                BeginInsertStatement(tableName, ignoreCounters >= 0, out var beginDelimiter, out var endDelimiter);

            var otherFieldValues = new WritableTuple<string, object>[0];
            insertSql = AddColumnList(otherFieldValues, sourceDataRowColumnNames, ignoreCounters,
                sourceDataRowTableColumnsCount, insertSql, beginDelimiter, endDelimiter);
            insertSql = AddOtherFieldValues(otherFieldValues, insertSql, beginDelimiter, endDelimiter);

            insertSql = AddValues(otherFieldValues, ignoreCounters >= 0, 
                sourceDataRowTableColumnsCount, insertSql, ref offset, where);

            if (ignoreCounters >= 0)
            {
                insertSql += ArrangeInsertForCountersInternal(tableName, false);
            }

            return insertSql;
        }

        internal string CreateInsertStatementInternal(DbDataReader sourceDataReader, string tableName,
            ref string[] columnNames, WritableTuple<string, object>[] otherFieldValues, string where)
        {
            string insertSql;
            if (columnNames == null)
            {
                columnNames = ColumnNamesExtractor.Instance.ExtractDefaultColumnNames(sourceDataReader);
            }

            var beginDelimiter = _context.DatabaseModel.BeginDelimiter;
            var endDelimiter = _context.DatabaseModel.EndDelimiter;
            if (beginDelimiter == string.Empty || tableName.Contains(beginDelimiter))
            {
                beginDelimiter = string.Empty;
            }

            if (endDelimiter == string.Empty || tableName.Contains(endDelimiter))
            {
                endDelimiter = string.Empty;
            }

            if (((DapperContext)_context).Factory.ProviderTypeNamespace != null && 
                ((DapperContext)_context).Factory.ProviderTypeNamespace.EndsWith($".{StandardProviders.SqlClient}"))
            {
                insertSql =
                    $"IF (SELECT IDENT_CURRENT('{tableName}') )> 0 BEGIN SET IDENTITY_INSERT {tableName} ON END; ";
            }
            else
            {
                insertSql = string.Empty;
            }

            var tmp = insertSql;
            insertSql = $"{tmp}INSERT INTO {beginDelimiter}{tableName}{endDelimiter}(";
            for (var i = 0; i < sourceDataReader.FieldCount; i++)
            {
                insertSql = insertSql + _context.DatabaseModel.BeginDelimiter + sourceDataReader.GetName(i) +
                            _context.DatabaseModel.EndDelimiter;
                if (i != sourceDataReader.FieldCount - 1 || otherFieldValues.Length > 0)
                {
                    insertSql = $"{insertSql}, ";
                }
                else
                {
                    insertSql = $"{insertSql}) SELECT ";
                }
            }

            for (var i = 0; i < otherFieldValues.Length; i++)
            {
                insertSql = insertSql + _context.DatabaseModel.BeginDelimiter + otherFieldValues[i].Item1 +
                            _context.DatabaseModel.EndDelimiter;
                if (i != otherFieldValues.Length - 1)
                {
                    insertSql = $"{insertSql}, ";
                }
                else
                {
                    insertSql = $"{insertSql}) SELECT ";
                }
            }

            for (var ii = 0; ii < columnNames.Length; ii++)
            {
                insertSql += columnNames[ii];
                if (ii != columnNames.Length - 1 || otherFieldValues.Length > 0)
                {
                    insertSql = $"{insertSql}, ";
                }
                else
                {
                    insertSql = $"{insertSql} {where}";
                }
            }

            for (var ii = 0; ii < otherFieldValues.Length; ii++)
            {
                insertSql = $"{insertSql}{otherFieldValues[ii].Item2}";
                if (ii != otherFieldValues.Length - 1)
                {
                    insertSql = $"{insertSql}, ";
                }
                else
                {
                    insertSql = $"{insertSql} {where}";
                }
            }

            return insertSql;
        }

        internal string CreateSelectStatementInternal(string tableName, string[] columnsInSelectList,
            string[] columnsUsedInWhere, Operators[] operators, ref int initialOffset)
        {
            var beginDelimiter = _context.DatabaseModel.BeginDelimiter;
            var endDelimiter = _context.DatabaseModel.EndDelimiter;
            var selectList = string.Empty;
            if (columnsInSelectList == null || columnsInSelectList.Length == 0)
            {
                selectList = "*";
            }
            else
            {
                for (var i = 0; i < columnsInSelectList.Length; i++)
                {
                    var tmp = selectList;
                    selectList = $"{tmp}{beginDelimiter}{columnsInSelectList[i]}{endDelimiter} ";
                    if (i != columnsInSelectList.Length - 1)
                    {
                        selectList = $"{selectList}, ";
                    }
                }
            }

            var b = tableName.Contains(".");
            var delimiter = b ? string.Empty : beginDelimiter;
            var selectSql =
                $"SELECT {selectList} FROM {delimiter}{tableName}{(b ? string.Empty : endDelimiter)}";
            string returnVal;
            if (columnsUsedInWhere == null || columnsUsedInWhere.Length <= 0)
            {
                returnVal = selectSql;
            }
            else
            {
                var where = new WhereBuilderInternal(_context).MakePrimaryKeysWhere(columnsUsedInWhere, 
                    operators, ref initialOffset);
                returnVal =
                    $"{selectSql} WHERE {where}";
            }

            return returnVal;
        }

        internal string CreateUpdateStatementInternal(string tableName, string[] primaryKeys,
            string[] sourceDataRowTableColumnNames, ref int offset)
        {
            var beginDelimiter = _context.DatabaseModel.BeginDelimiter;
            var endDelimiter = _context.DatabaseModel.EndDelimiter;
            var updateSql = $"UPDATE {beginDelimiter}{tableName}{endDelimiter} SET ";
            for (var i = 0; i < sourceDataRowTableColumnNames.Length; i++)
            {
                object tmp = updateSql;
                var columnName = sourceDataRowTableColumnNames[i];
                updateSql = $"{tmp}{beginDelimiter}{columnName}{endDelimiter} = {{{i + offset}}}";
                if (i != sourceDataRowTableColumnNames.Length - 1)
                {
                    updateSql = $"{updateSql}, ";
                }
                else
                {
                    updateSql = $"{updateSql} WHERE ";
                }
            }

            offset += sourceDataRowTableColumnNames.Length;

            var initialOffset = offset;
            var returnVal = updateSql + 
                            new WhereBuilderInternal(_context).MakePrimaryKeysWhere(primaryKeys,
                                ref initialOffset);
            offset += sourceDataRowTableColumnNames.Length;
            return returnVal;
        }

        internal string CreateUpdateStatementInternal(DbDataReader sourceDataReader, string tableName,
            string[] columnsUsedInWhere, DbParameter[] parameters)
        {
            var beginDelimiter = _context.DatabaseModel.BeginDelimiter;
            var endDelimiter = _context.DatabaseModel.EndDelimiter;
            if (beginDelimiter == string.Empty || tableName.Contains(beginDelimiter))
            {
                beginDelimiter = string.Empty;
            }

            if (endDelimiter == string.Empty || tableName.Contains(endDelimiter))
            {
                endDelimiter = string.Empty;
            }

            var updateSql = $"UPDATE {beginDelimiter}{tableName}{endDelimiter} SET ";
            for (var i = 0; i < sourceDataReader.FieldCount; i++)
            {
                var tmp = updateSql;
                var name = sourceDataReader.GetName(i);
                var delimiter = _context.DatabaseModel.BeginDelimiter;
                var parameterName = parameters[i].ParameterName;
                updateSql =
                    $"{tmp}{delimiter}{name}{_context.DatabaseModel.EndDelimiter} = {parameterName}";
                if (i != sourceDataReader.FieldCount - 1)
                {
                    updateSql = $"{updateSql}, ";
                }
                else
                {
                    updateSql = $"{updateSql} WHERE ";
                }
            }

            var returnVal = updateSql +
                            new WhereBuilderInternal(_context).MakePrimaryKeysWhere(columnsUsedInWhere,
                                ParameterNamesUtility.GetParameterNamesFromParameters(
                                        parameters, sourceDataReader.FieldCount));
            return returnVal;
        }

        private string AddColumnList(WritableTuple<string, object>[] otherFieldValues,
            WritableTuple<string, object>[] sourceDataRowColumnNames,
            int ignoreCounters, int sourceDataRowTableColumnsCount, string insertSql, string beginDelimiter,
            string endDelimiter)
        {
            for (var i = 0; i < sourceDataRowTableColumnsCount; i++)
            {
                if (ignoreCounters >= 0)
                {
                    if (i != ignoreCounters)
                    {
                        insertSql = insertSql + beginDelimiter +
                                    sourceDataRowColumnNames[i].Item1 + endDelimiter;
                    }

                    if (i != ignoreCounters ||
                        otherFieldValues.Length != 0 && i == sourceDataRowTableColumnsCount - 1)
                    {
                        insertSql += i != ignoreCounters || i != sourceDataRowTableColumnsCount - 1 ? ", " : 
                            string.Empty;
                        if (otherFieldValues.Length == 0 && i == sourceDataRowTableColumnsCount - 1)
                        {
                            if (otherFieldValues.Length == 0)
                            {
                                insertSql = $"{insertSql}) SELECT ";
                                break;
                            }
                        }
                    }
                }
                else
                {
                    insertSql = insertSql + beginDelimiter +
                                sourceDataRowColumnNames[i].Item1 + endDelimiter +
                                (i != sourceDataRowTableColumnsCount - 1 ? ", " : string.Empty);
                    if (i == sourceDataRowTableColumnsCount - 1 && otherFieldValues.Length == 0)
                    {
                        insertSql = $"{insertSql}) SELECT ";
                        break;
                    }
                }
            }

            return insertSql;
        }

        private string AddOtherFieldValues(WritableTuple<string, object>[] otherFieldValues, string insertSql,
            string beginDelimiter, string endDelimiter)
        {
            for (var i = 0; i < otherFieldValues.Length; i++)
            {
                insertSql = insertSql + beginDelimiter +
                            otherFieldValues[i].Item1 + endDelimiter;
                if (i != otherFieldValues.Length - 1)
                {
                    insertSql += ", ";
                }
                else
                {
                    insertSql = $"{insertSql}) SELECT ";
                }
            }

            return insertSql;
        }

        private string AddValues(WritableTuple<string, object>[] otherFieldValues, bool ignoreCounters,
            int sourceDataRowTableColumnsCount, string insertSql, ref int offset, string where)
        {
            var count = sourceDataRowTableColumnsCount + (ignoreCounters ? -1 : 0);
            for (var i = 0; i < count; i++)
            {
                insertSql = $"{(object)insertSql}{{{i + offset}}}";
                insertSql += i < sourceDataRowTableColumnsCount - 1 ? ", " : string.Empty;
            }

            offset += count;

            if (otherFieldValues.Length == 0)
            {
                insertSql = $"{insertSql} {where}";
            }

            for (var ii = 0; ii < otherFieldValues.Length; ii++)
            {
                var n = offset + ii + sourceDataRowTableColumnsCount + (ignoreCounters ? -1 : 0);
                insertSql =
                    $"{insertSql} {{{n}}}";
                if (ii != otherFieldValues.Length - 1)
                {
                    insertSql += $" {where}";
                }
                else
                {
                    insertSql += where;
                }
            }

            offset += otherFieldValues.Length;
            return insertSql;
        }

        private string BeginInsertStatement(string tableName, bool ignoreCounters, out string beginDelimiter,
            out string endDelimiter)
        {
            beginDelimiter = _context.DatabaseModel.BeginDelimiter;
            endDelimiter = _context.DatabaseModel.EndDelimiter;
            string tmp;
            if (ignoreCounters)
            {
                tmp = ArrangeInsertForCountersInternal(tableName, true);
            }
            else
            {
                tmp = string.Empty;
            }

            return $"{tmp}INSERT INTO {beginDelimiter}{tableName}{endDelimiter}(";
        }

        private WritableTuple<string, object>[] GetColumnValues(WritableTuple<string, object>[] columnValues,
            WritableTuple<string, object>[] sourceDataRowColumnNames, int sourceDataRowTableColumnsCount)
        {
            if (columnValues == null)
            {
                var tableContainingNamesColumnNames =
                    new WritableTuple<string, object>[sourceDataRowTableColumnsCount];
                for (var i = 0; i < sourceDataRowTableColumnsCount; i++)
                {
                    tableContainingNamesColumnNames[i] = sourceDataRowColumnNames[i];
                }

                columnValues = ColumnNamesExtractor.Instance.ExtractDefaultColumnNames(
                    tableContainingNamesColumnNames);
            }

            return columnValues;
        }
    }
}