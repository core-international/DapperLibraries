using System.Data.Common;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.Models;

namespace DapperLibrary.Internals.DataAccess
{
    internal class WhereBuilderInternal
    {
        private readonly DapperContext context;

        public WhereBuilderInternal(DapperContext database)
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
            return MakePrimaryKeysWhere(primaryKeys, null, parameters, initialOffset, useParameterName);
        }

        public string MakePrimaryKeysWhere(string[] primaryKeys, Operators[] operators, ref int initialOffset)
        {
            var whereSql = "";
            for (var i = 0; i < primaryKeys.Length; i++)
            {
                object tmp = whereSql;
                if (operators == null || operators[i] == Operators.Equal)
                {
                    whereSql = string.Concat(tmp, "(",
                        context.DatabaseModel.BeginDelimiter + primaryKeys[i] + context.DatabaseModel.EndDelimiter,
                        " = {",
                        i + initialOffset, "} OR (",
                        context.DatabaseModel.BeginDelimiter + primaryKeys[i] + context.DatabaseModel.EndDelimiter,
                        " IS NULL AND {", i + initialOffset, "} IS NULL) )");
                }
                else if (operators[i] == Operators.NotEqual)
                {
                    whereSql = string.Concat(tmp, "(",
                        context.DatabaseModel.BeginDelimiter + primaryKeys[i] + context.DatabaseModel.EndDelimiter,
                        " != {",
                        i + initialOffset, "} OR (",
                        context.DatabaseModel.BeginDelimiter + primaryKeys[i] + context.DatabaseModel.EndDelimiter,
                        " IS NULL AND {", i + initialOffset, "} IS NOT NULL) OR (",
                        context.DatabaseModel.BeginDelimiter + primaryKeys[i] + context.DatabaseModel.EndDelimiter,
                        " IS NOT NULL AND {", i + initialOffset, "} IS NULL))");
                }
                else
                {
                    whereSql = string.Concat(tmp, "(",
                        context.DatabaseModel.BeginDelimiter + primaryKeys[i] + context.DatabaseModel.EndDelimiter,
                        " " + OperatorUtility.ToString(operators[i]) + " {", i + initialOffset, "})");
                }

                if (i != primaryKeys.Length - 1)
                {
                    whereSql = whereSql + " AND ";
                }
            }

            initialOffset += primaryKeys.Length;

            return whereSql;
        }

        public string MakePrimaryKeysWhere(string[] primaryKeys, Operators[] operators,
            string[] parameterNames)
        {
            var whereSql = "";
            for (var i = 0; i < primaryKeys.Length && i < parameterNames.Length; i++)
            {
                var tmp = whereSql;
                if (operators == null || operators[i] == Operators.Equal)
                {
                    whereSql = string.Concat(new object[]
                    {
                        tmp, "(",
                        context.DatabaseModel.BeginDelimiter + primaryKeys[i] + context.DatabaseModel.EndDelimiter,
                        " = " + parameterNames[i] + " OR (",
                        context.DatabaseModel.BeginDelimiter + primaryKeys[i] + context.DatabaseModel.EndDelimiter,
                        " IS NULL AND " + parameterNames[i] + " IS NULL) )"
                    });
                }
                else if (operators[i] == Operators.NotEqual)
                {
                    whereSql = string.Concat(new object[]
                    {
                        tmp, "(",
                        context.DatabaseModel.BeginDelimiter + primaryKeys[i] + context.DatabaseModel.EndDelimiter,
                        " != " + parameterNames[i] + " OR (",
                        context.DatabaseModel.BeginDelimiter + primaryKeys[i] + context.DatabaseModel.EndDelimiter,
                        " IS NULL AND " + parameterNames[i] + " IS NOT NULL) OR (",
                        context.DatabaseModel.BeginDelimiter + primaryKeys[i] + context.DatabaseModel.EndDelimiter,
                        " IS NOT NULL AND " + parameterNames[i] + " IS NULL))"
                    });
                }
                else
                {
                    whereSql = string.Concat(new object[]
                    {
                        tmp, "(",
                        context.DatabaseModel.BeginDelimiter + primaryKeys[i] + context.DatabaseModel.EndDelimiter,
                        " " + OperatorUtility.ToString(operators[i]) + parameterNames[i] +
                        ")"
                    });
                }

                if (i != primaryKeys.Length - 1)
                {
                    whereSql = whereSql + " AND ";
                }
            }

            return whereSql;
        }

        public string MakePrimaryKeysWhere(string[] primaryKeys, Operators[] operators,
            DbParameter[] parameters, int initialOffset, bool useParameterName)
        {
            var whereSql = "";
            for (var i = 0; i < primaryKeys.Length; i++)
            {
                if (operators == null || operators[i] == Operators.Equal)
                {
                    whereSql = string.Concat(new object[]
                    {
                        whereSql,
                        $"({context.EncloseInIdentifiers(primaryKeys[i])} = {GetParameterName(parameters, initialOffset, i, useParameterName)} OR (",
                        context.EncloseInIdentifiers(primaryKeys[i]),
                        $" IS NULL AND {GetParameterName(parameters, initialOffset, i, useParameterName)} IS NULL))"
                    });
                }
                else if (operators[i] == Operators.NotEqual)
                {
                    whereSql = string.Concat(new object[]
                    {
                        whereSql,
                        $"({context.EncloseInIdentifiers(primaryKeys[i])} != {GetParameterName(parameters, initialOffset, i, useParameterName)} OR (",
                        context.EncloseInIdentifiers(primaryKeys[i]),
                        $" IS NULL AND {GetParameterName(parameters, initialOffset, i, useParameterName)} IS NOT NULL) OR (",
                        context.EncloseInIdentifiers(primaryKeys[i]),
                        $" IS NOT NULL AND {GetParameterName(parameters, initialOffset, i, useParameterName)} IS NULL))"
                    });
                }
                else
                {
                    whereSql = string.Concat(new object[]
                    {
                        whereSql, $"({context.DatabaseModel.BeginDelimiter + primaryKeys[i] + context.DatabaseModel.EndDelimiter} " +
                                  $"{OperatorUtility.ToString(operators[i])} {GetParameterName(parameters, initialOffset, i, useParameterName)})"
                    });
                }

                if (i != primaryKeys.Length - 1)
                {
                    whereSql = whereSql + " AND ";
                }
            }

            if (whereSql == "")
            {
                whereSql = "(1=1)";
            }

            return whereSql;
        }

        public string MakePrimaryKeysWhere(string[] primaryKeys, DbParameter[] parameters, int initialOffset)
        {
            return MakePrimaryKeysWhere(primaryKeys, null, parameters, initialOffset, true);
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

            int index = i + initialOffset;
            return $"{{{index}}}";
        }
    }
}