using System;
using System.Collections.Generic;
using System.Linq;
using DapperLibrary.Data.Context;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces.Data;

namespace DapperLibrary.Data.Helpers;

internal static class JoinWhereHelper
{
    public static string CreateFullJoin(IDapperContext database, ITableMetadata schemaFromSelect, string sourceTable,
        string targetTable, IDictionary<string, object>? dictionary = null)
    {
        return string.Join(" AND ", schemaFromSelect.FieldNames.Select(s =>
                    $"({PutPrefixOnName(database, sourceTable, s)}={GetValueUsingDictionary(database, targetTable, dictionary, s)} OR " +
                    $"{PutPrefixOnName(database, sourceTable, s)} IS NULL AND {GetValueUsingDictionary(database, targetTable, dictionary, s)} IS NULL)")
#if NET35
                .ToArray()
#endif
        );
    }

    public static string CreateFullJoin(IDapperContext database, ITableMetadata schemaFromSelect,
        IDictionary<string, object>? dictionary = null)
    {
        return CreateFullJoin(database, schemaFromSelect, "a", "b", dictionary);
    }

    public static string CreateFullSet(IDapperContext database, ITableMetadata? schemaFromSelect, string sourceTable,
        string targetTable, IDictionary<string, object>? dictionary = null)
    {
        var fieldNames = schemaFromSelect?.FieldNames ?? dictionary?.Keys ?? new string[0];
        return string.Join(", ", fieldNames.Select(s =>
                    $"{PutPrefixOnName(database, sourceTable, s)}={GetValueUsingDictionary(database, targetTable, dictionary, s)}")
#if NET35
                .ToArray()
#endif
        );
    }

    public static string CreateFullSet(IDapperContext database, ITableMetadata schemaFromSelect,
        IDictionary<string, object>? dictionary = null)
    {
        return CreateFullSet(database, schemaFromSelect, "a", "b", dictionary);
    }

    public static string CreateJoin(IDapperContext database, ITableMetadata? schemaFromSelect, string sourceTable,
        string targetTable, IDictionary<string, object>? dictionary = null)
    {
        return string.Join(" AND ", (schemaFromSelect?.PrimaryKeys.Select(s =>
                    $"{PutPrefixOnName(database, sourceTable, s)}={GetValueUsingDictionary(database, targetTable, dictionary, s)}")?? new string[0])
#if NET35
                .ToArray()
#endif
        );
    }

    public static string CreateJoin(IDapperContext database, ITableMetadata? schemaFromSelect,
        IDictionary<string, object>? dictionary = null)
    {
        return CreateJoin(database, schemaFromSelect, "a", "b", dictionary);
    }

    public static string CreateWhere(IDapperContext database, ITableMetadata? schemaFromSelect)
    {
        return string.Join(" AND ", (schemaFromSelect?.PrimaryKeys.Select(s =>
                    $"b.{database.EncloseInIdentifiers(s)} IS NULL")
#if NET35
                        .ToArray()
#endif
                        ?? new string[0])
        );
    }

    public static object GetValueUsingDictionary(IDapperContext database, string targetTable,
        IDictionary<string, object>? dictionary,
        string s)
    {
        var valueUsingDictionary = GetValueUsingDictionary(dictionary, s, targetTable);
        if (valueUsingDictionary != null)
        {
            return valueUsingDictionary;
        }

        return PutPrefixOnName(database, targetTable, s);
    }

    public static object? GetValueUsingDictionary(IDictionary<string, object>? dictionary, string key,
        string? parameter = null)
    {
        if (dictionary?.ContainsKey(key) ?? false)
        {
            var value = dictionary[key];
            if (value is Func<string?> func)
            {
                return func.Invoke();
            }

            if (value is Func<string?, string> funcString)
            {
                return funcString.Invoke(parameter);
            }

            return value;
        }

        return null;
    }

    public static string PutPrefixOnName(IDapperContext database, string prefix, string name)
    {
        return $"{database.EncloseInIdentifiers(prefix)}.{database.EncloseInIdentifiers(name)}";
    }
}