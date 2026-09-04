using System;
using System.Collections.Generic;
using System.Linq;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.Interfaces.Data;

namespace DapperLibrary.Internals.Extensions;

internal static class JoinWhereHelper
{
    public static string CreateFullJoin(this IDapperContext database, ITableMetadata schemaFromSelect, 
        string sourceTable,
        string targetTable, IDictionary<string, object>? dictionary = null)
    {
        return string.Join(" AND ", schemaFromSelect.FieldNames.Select(s =>
                    $"({PutPrefixOnName(database, sourceTable, s)}={GetValueUsingDictionary(
                        database, targetTable, dictionary, s)} OR " +
                    $"{PutPrefixOnName(database, 
                        sourceTable, s)} IS NULL AND {GetValueUsingDictionary(database, 
                        targetTable, dictionary, s)} IS NULL)")
#if NET35
                .ToArray()
#endif
        );
    }

    public static string CreateFullJoin(this IDapperContext database, ITableMetadata schemaFromSelect,
        IDictionary<string, object>? dictionary = null)
    {
        return CreateFullJoin(database, schemaFromSelect, "a", "b", dictionary);
    }

    public static string CreateFullSet(this IDapperContext database, ITableMetadata? schemaFromSelect, 
        string sourceTable, string targetTable, IDictionary<string, object>? dictionary = null)
    {
        var fieldNames = schemaFromSelect?.FieldNames ?? dictionary?.Keys ?? new string[0];
        return string.Join(", ", fieldNames.Select(s =>
                    $"{PutPrefixOnName(database, sourceTable, s)}={GetValueUsingDictionary(
                        database, targetTable, dictionary, s)}")
#if NET35
                .ToArray()
#endif
        );
    }

    public static string CreateFullSet(this IDapperContext database, ITableMetadata schemaFromSelect,
        IDictionary<string, object>? dictionary = null)
    {
        return CreateFullSet(database, schemaFromSelect, "a", "b", dictionary);
    }

    public static string CreateJoin(this IDapperContext database, ITableMetadata? schemaFromSelect, 
        string sourceTable,
        string targetTable, IDictionary<string, object>? dictionary = null)
    {
#if NET35
        string Method(string s)
        {
            return $"{PutPrefixOnName(database, sourceTable, s)}={GetValueUsingDictionary(database, 
                targetTable, dictionary, s)}";
        }

        var strings = schemaFromSelect?.PrimaryKeys.Select(Method).ToArray() ?? new string[0];
        return string.Join(" AND ", strings);
#else
        var enumerable = schemaFromSelect?.PrimaryKeys.Select(s =>
            $"{PutPrefixOnName(database, sourceTable, s)}={GetValueUsingDictionary(database, 
                targetTable, dictionary, s)}");
        return string.Join(" AND ", enumerable ?? []);
#endif
    }

    public static string CreateJoin(this IDapperContext database, ITableMetadata? schemaFromSelect,
        IDictionary<string, object>? dictionary = null)
    {
        return CreateJoin(database, schemaFromSelect, "a", "b", dictionary);
    }

    public static string CreateWhere(this IDapperContext database, ITableMetadata? schemaFromSelect)
    {
        return string.Join(" AND ", schemaFromSelect?.PrimaryKeys.Select(s =>
                                        $"b.{database.DatabaseModel.EncloseInIdentifiers(s)} IS NULL")
#if NET35
                        .ToArray()
#endif
                                    ?? new string[0]
        );
    }

    public static object GetValueUsingDictionary(this IDapperContext database, string targetTable,
        IDictionary<string, object>? dictionary, string s)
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

    public static string PutPrefixOnName(this IDapperContext database, string prefix, string name)
    {
        return $"{database.DatabaseModel.EncloseInIdentifiers(prefix)}.{database.DatabaseModel.EncloseInIdentifiers(name)}";
    }
}