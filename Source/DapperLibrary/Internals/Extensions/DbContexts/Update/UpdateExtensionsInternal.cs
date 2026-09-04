using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using DapperLibrary.DbContexts.Model;

namespace DapperLibrary.DbContexts.Update;

public static class UpdateExtensionsInternal
{
    extension(IDapperContext context)
    {
        public (string Sql, object?[] Parameters) ToUpdateStatement(DataRow rowOriginal,
            DataRow rowUpdated, string[] primaryKeys, string? tableName = null,
            bool generateStatement = true, bool setAllFields = false)
        {
            if (rowOriginal == null)
                throw new ArgumentNullException(nameof(rowOriginal));
            if (rowUpdated == null)
                throw new ArgumentNullException(nameof(rowUpdated));
            if (rowOriginal.Table.Columns.Count != rowUpdated.Table.Columns.Count)
                throw new ArgumentException("Rows must have the same schema.");

            tableName ??= rowUpdated.Table.TableName;
            if (tableName.IsNullOrWhiteSpace())
                throw new ArgumentException("Table name is required (either from DataTable.TableName or " +
                                            "parameter).");

            var columns = rowUpdated.Table.Columns.Cast<DataColumn>().ToArray();
            var parameters = new List<object?>();
            var index = 0;

            var setClauses = GenerateSetClauses(context, rowOriginal, rowUpdated, columns, generateStatement,
                parameters, ref index, setAllFields);

            var whereClauses = GetWhereClause(context, rowOriginal, rowUpdated, primaryKeys,
                columns, index, parameters, generateStatement);

            var updateStatement = generateStatement ? GetUpdateStatement(context, tableName,
                setClauses, whereClauses) : string.Empty;
            return (updateStatement, parameters.ToArray());
        }
    }

    private static string GetUpdateStatement(IDapperContext context, string tableName,
        List<string> setClauses, List<string>? whereClauses)
    {
        var sql = new StringBuilder();
        sql.AppendLine($"UPDATE {context.DatabaseModel.EncloseInIdentifiers(tableName)}");
        sql.AppendLine($"SET {string.Join(", ", setClauses.ToArray())}");
        sql.AppendLine($"WHERE {string.Join(" AND ", whereClauses!.ToArray())};");

        var updateStatement = sql.ToString();
        return updateStatement;
    }

    private static List<string> GenerateSetClauses(IDapperContext context, DataRow rowOriginal,
        DataRow rowUpdated, DataColumn[] columns, bool generateSet, List<object?> parameters,
        ref int index, bool setAllFields)
    {
        var setClauses = new List<string>();
        // Build SET clause for changed columns
        foreach (var col in columns)
        {
            var newVal = rowUpdated[col.ColumnName];
            var changed = setAllFields;
            if (!setAllFields)
            {
                var oldVal = rowOriginal[col.ColumnName];

                var bothNull = oldVal == DBNull.Value && newVal == DBNull.Value;
                changed = !bothNull && !Equals(oldVal, newVal);
            }

            if (changed)
            {
                if (generateSet)
                    setClauses.Add($"{context.DatabaseModel.EncloseInIdentifiers(col.ColumnName)} = {{{index}}}");
                parameters.Add(newVal == DBNull.Value ? null : newVal);
                index++;
            }
        }

        if (setClauses.Count == 0)
            throw new InvalidOperationException("No changes detected between rows.");
        return setClauses;
    }

    private static List<string>? GetWhereClause(IDapperContext context, DataRow rowOriginal,
        DataRow rowUpdated, string[]? primaryKeys, DataColumn[] columns, int index, List<object?> parameters,
        bool generateWhere)
    {
        if (!generateWhere)
        {
            return null;
        }
        var whereClauses = new List<string>();
        // Build WHERE clause for optimistic concurrency (compare all original values) if primaryKeys is NULL
        foreach (var col in primaryKeys != null ? primaryKeys.Select(pk =>
                     rowUpdated.Table.Columns[pk]) : columns)
        {
            var oldVal = rowOriginal[col.ColumnName];
            if (generateWhere)
            {
                var encloseInIdentifiers = context.DatabaseModel.EncloseInIdentifiers(col.ColumnName);
                whereClauses.Add($"({encloseInIdentifiers} IS NULL AND {{{index}}} IS NULL OR " +
                                 $"{encloseInIdentifiers} = {{{index}}})");
            }
            parameters.Add(oldVal);
            index++;
        }

        return whereClauses;
    }
}