using System.Data.Common;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Model;

namespace DapperLibrary.DataAccess
{
    internal class WhereBuilderInternal
    {
        private readonly IDapperContext context;

        public WhereBuilderInternal(IDapperContext database)
        {
            context = database;
        }

        public string MakePrimaryKeysWhere(string[] primaryKeys, ref int initialOffset)
        {
            return MakePrimaryKeysWhere(primaryKeys, null, ref initialOffset);
        }

        public string MakePrimaryKeysWhere(string[] primaryKeys, string[] parameterNames)
        {
            return MakePrimaryKeysWhere(primaryKeys, null, parameterNames);
        }

        public string MakePrimaryKeysWhere(string[] primaryKeys, DbParameter[] parameters, int initialOffset,
            bool useParameterName)
        {
            return MakePrimaryKeysWhere(primaryKeys, null, parameters, initialOffset, 
                useParameterName);
        }

        public string MakePrimaryKeysWhere(string[] primaryKeys, Operators[] operators, ref int initialOffset)
        {
            var whereSql = string.Empty;
            for (var i = 0; i < primaryKeys.Length; i++)
            {
                object tmp = whereSql;
                if (operators == null || operators[i] == Operators.Equal)
                {
                    whereSql =
                        $"{tmp}({context.DatabaseModel.BeginDelimiter + primaryKeys[i] + context.DatabaseModel.EndDelimiter} = {{{i + initialOffset}}} OR ({context.DatabaseModel.BeginDelimiter + primaryKeys[i] + context.DatabaseModel.EndDelimiter} IS NULL AND {{{i + initialOffset}}} IS NULL) )";
                }
                else if (operators[i] == Operators.NotEqual)
                {
                    whereSql =
                        $"{tmp}({context.DatabaseModel.BeginDelimiter + primaryKeys[i] + context.DatabaseModel.EndDelimiter} != {{{i + initialOffset}}} OR ({context.DatabaseModel.BeginDelimiter + primaryKeys[i] + context.DatabaseModel.EndDelimiter} IS NULL AND {{{i + initialOffset}}} IS NOT NULL) OR ({context.DatabaseModel.BeginDelimiter + primaryKeys[i] + context.DatabaseModel.EndDelimiter} IS NOT NULL AND {{{i + initialOffset}}} IS NULL))";
                }
                else
                {
                    whereSql =
                        $"{tmp}({context.DatabaseModel.BeginDelimiter + primaryKeys[i] + context.DatabaseModel.EndDelimiter}{$" {OperatorUtility.ToString(operators[i])} {{"}{i + initialOffset}}})";
                }

                if (i != primaryKeys.Length - 1)
                {
                    whereSql = $"{whereSql} AND ";
                }
            }

            initialOffset += primaryKeys.Length;

            return whereSql;
        }

        public string MakePrimaryKeysWhere(string[] primaryKeys, Operators[] operators,
            string[] parameterNames)
        {
            var whereSql = string.Empty;
            for (var i = 0; i < primaryKeys.Length && i < parameterNames.Length; i++)
            {
                var tmp = whereSql;
                if (operators == null || operators[i] == Operators.Equal)
                {
                    whereSql = string.Concat(new object[]
                    {
                        tmp, "(",
                        context.DatabaseModel.BeginDelimiter + primaryKeys[i] + 
                        context.DatabaseModel.EndDelimiter,
                        $" = {parameterNames[i]} OR (",
                        context.DatabaseModel.BeginDelimiter + primaryKeys[i] + 
                        context.DatabaseModel.EndDelimiter,
                        $" IS NULL AND {parameterNames[i]} IS NULL) )"
                    });
                }
                else if (operators[i] == Operators.NotEqual)
                {
                    whereSql = string.Concat(new object[]
                    {
                        tmp, "(",
                        context.DatabaseModel.BeginDelimiter + primaryKeys[i] + 
                        context.DatabaseModel.EndDelimiter,
                        $" != {parameterNames[i]} OR (",
                        context.DatabaseModel.BeginDelimiter + primaryKeys[i] + 
                        context.DatabaseModel.EndDelimiter,
                        $" IS NULL AND {parameterNames[i]} IS NOT NULL) OR (",
                        context.DatabaseModel.BeginDelimiter + primaryKeys[i] + 
                        context.DatabaseModel.EndDelimiter,
                        $" IS NOT NULL AND {parameterNames[i]} IS NULL))"
                    });
                }
                else
                {
                    whereSql = string.Concat(new object[]
                    {
                        tmp, "(",
                        context.DatabaseModel.BeginDelimiter + primaryKeys[i] + 
                        context.DatabaseModel.EndDelimiter,
                        $" {OperatorUtility.ToString(operators[i])}{parameterNames[i]})"
                    });
                }

                if (i != primaryKeys.Length - 1)
                {
                    whereSql = $"{whereSql} AND ";
                }
            }

            return whereSql;
        }

        public string MakePrimaryKeysWhere(string[] primaryKeys, Operators[] operators,
            DbParameter[] parameters, int initialOffset, bool useParameterName)
        {
            var whereSql = string.Empty;
            for (var i = 0; i < primaryKeys.Length; i++)
            {
                var encloseInIdentifiers = context.DatabaseModel.EncloseInIdentifiers(primaryKeys[i]);
                var parameterName = GetParameterName(parameters, initialOffset, i, useParameterName);
                if (operators == null || operators[i] == Operators.Equal)
                {
                    whereSql = string.Concat(new object[]
                    {
                        whereSql,
                        $"({encloseInIdentifiers} = {parameterName} OR (",
                        encloseInIdentifiers,
                        $" IS NULL AND {parameterName} IS NULL))"
                    });
                }
                else if (operators[i] == Operators.NotEqual)
                {
                    whereSql = string.Concat(new object[]
                    {
                        whereSql,
                        $"({encloseInIdentifiers} != {parameterName} OR (",
                        encloseInIdentifiers,
                        $" IS NULL AND {parameterName} IS NOT NULL) OR (",
                        encloseInIdentifiers,
                        $" IS NOT NULL AND {parameterName} IS NULL))"
                    });
                }
                else
                {
                    var primaryKey = context.DatabaseModel.BeginDelimiter + primaryKeys[i] + 
                                     context.DatabaseModel.EndDelimiter;
                    whereSql = string.Concat(new object[]
                    {
                        whereSql, $"({primaryKey} {OperatorUtility.ToString(operators[i])} {parameterName})"
                    });
                }

                if (i != primaryKeys.Length - 1)
                {
                    whereSql += " AND ";
                }
            }

            if (whereSql == string.Empty)
            {
                whereSql = "(1=1)";
            }

            return whereSql;
        }

        public string MakePrimaryKeysWhere(string[] primaryKeys, DbParameter[] parameters, int initialOffset)
        {
            return MakePrimaryKeysWhere(primaryKeys, null, parameters, initialOffset, 
                true);
        }

        public string MakePrimaryKeysWhere(string[] primaryKeys, Operators[] operators,
            DbParameter[] parameters, int initialOffset)
        {
            return MakePrimaryKeysWhere(primaryKeys, operators,
                parameters, initialOffset, true);
        }

        private string GetParameterName(DbParameter[] parameters, int initialOffset, int i,
            bool useParameterName)
        {
            if (useParameterName)
            {
                return parameters[i + initialOffset].ParameterName;
            }

            var index = i + initialOffset;
            return $"{{{index}}}";
        }
    }
}