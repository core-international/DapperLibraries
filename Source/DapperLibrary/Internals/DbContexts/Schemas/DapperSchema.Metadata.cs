using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using DapperLibrary.Cache;
using DapperLibrary.Model;

namespace DapperLibrary.DbContexts.Schemas;

/// <summary>
/// The plumbing every metadata listing goes through. ADO.NET fixes almost nothing about its schema
/// collections: the collection names vary by provider (MySQL spells one of them
/// "Procedure Parameters"), the column names vary (Oracle names its procedure column OBJECT_NAME
/// where SQL Server names it ROUTINE_NAME), the column order varies, and a provider is free to
/// implement none of them at all. So collection names are probed against the provider's own
/// MetaDataCollections list, columns are located by inspecting their names rather than by ordinal,
/// and a collection an engine does not implement reads as an empty one.
/// </summary>
internal partial class DapperSchema
{
    private static readonly string[] EmptyNames = new string[0];

    /// <summary>
    /// Reads a schema collection, taking the first of <paramref name="candidateCollectionNames"/>
    /// the provider actually offers. Never null: an engine with no such objects - SQLite has no
    /// stored procedures - yields a collection with no rows.
    /// </summary>
    private DataTable GetMetadataCollection(string connectionStringName, params string[] candidateCollectionNames)
    {
        var collection = GetCachedListing(connectionStringName,
            $"Collection_{string.Join("|", candidateCollectionNames)}",
            () =>
            {
                var connection = dapperContext.CreateConnection(connectionStringName);
                var wasClosed = connection.State != ConnectionState.Open;
                if (wasClosed)
                {
                    connection.OpenConnection();
                }

                try
                {
                    var collectionName = ResolveCollectionName(connection, candidateCollectionNames);
                    return collectionName == null ? new DataTable() : ReadCollection(connection, collectionName);
                }
                finally
                {
                    if (wasClosed)
                    {
                        connection.CloseConnection();
                    }
                }
            });

        return collection ?? new DataTable();
    }

    private static string? ResolveCollectionName(DbConnection connection, string[] candidateCollectionNames)
    {
        var available = GetAvailableCollectionNames(connection);
        foreach (var candidate in candidateCollectionNames)
        {
            var match = available.FirstOrDefault(name =>
                string.Equals(name, candidate, StringComparison.OrdinalIgnoreCase));
            if (match != null)
            {
                return match;
            }
        }

        // A provider that will not enumerate its collections may still serve them, so ask for the
        // first candidate and let ReadCollection absorb the refusal.
        return available.Count == 0 ? candidateCollectionNames.FirstOrDefault() : null;
    }

    private static List<string> GetAvailableCollectionNames(DbConnection connection)
    {
        try
        {
            var metaData = connection.GetSchema(DbMetaDataCollectionNames.MetaDataCollections);
            var nameIndex = FindColumnIndex(LowerCaseColumnNames(metaData),
                new[] { "collection", "name" }, new[] { "name" });

            return nameIndex == -1
                ? new List<string>()
                : metaData.Rows.Cast<DataRow>()
                    .Select(row => Convert.ToString(row.GetValue(nameIndex)) ?? string.Empty)
                    .Where(name => !name.IsNullOrWhiteSpace())
                    .ToList();
        }
        catch (Exception)
        {
            return new List<string>();
        }
    }

    private static DataTable ReadCollection(DbConnection connection, string collectionName)
    {
        try
        {
            return connection.GetSchema(collectionName) ?? new DataTable();
        }
        catch (Exception)
        {
            // Providers raise their own exception types for a collection they do not implement.
            // "This engine has no such objects" is an empty result, not a failure.
            return new DataTable();
        }
    }

    /// <summary>
    /// Caches a listing under a key that <see cref="CacheUtility.RemoveSchemaListingsFromCache"/>
    /// can evict wholesale, and that <see cref="DapperContext.CleanCacheForTable"/> still matches
    /// when the key names a table.
    /// </summary>
    private TValue? GetCachedListing<TValue>(string connectionStringName, string key, Func<TValue> getValue)
    {
        return CacheUtility.Instance.GetValueFromCache(
            $"{dapperContext.ConnectionStrings[connectionStringName].ConnectionString}" +
            $"{CacheUtility.SchemaListingCacheKeyMarker}{key}",
            getValue);
    }

    private static List<string> LowerCaseColumnNames(DataTable table)
    {
        return table.Columns.Cast<DataColumn>()
            .Select(column => column.ColumnName?.ToLowerInvariant() ?? string.Empty).ToList();
    }

    /// <summary>
    /// Locates a column by name. Each token set is a set of substrings the column name must contain,
    /// tried in order, so a caller states its preferences most specific first.
    /// </summary>
    private static int FindColumnIndex(IList<string> lowerCaseColumnNames, params string[][] tokenSets)
    {
        foreach (var tokens in tokenSets)
        {
            for (var index = 0; index < lowerCaseColumnNames.Count; index++)
            {
                if (tokens.All(token => lowerCaseColumnNames[index].Contains(token)))
                {
                    return index;
                }
            }
        }

        return -1;
    }

    /// <summary>
    /// False when the caller asked to filter by a name but the column carrying that name could not
    /// be located - listing every index in the database because the table column was unrecognised
    /// would be worse than listing none.
    /// </summary>
    private static bool CanFilter(int columnIndex, string? name)
    {
        return name.IsNullOrWhiteSpace() || columnIndex != -1;
    }

    private static bool RowMatches(DataRow row, int columnIndex, string? name)
    {
        if (columnIndex == -1 || name.IsNullOrWhiteSpace())
        {
            return true;
        }

        return string.Equals(Convert.ToString(row.GetValue(columnIndex)), name,
            StringComparison.OrdinalIgnoreCase);
    }

    private static DataRow[] OrderedByOrdinal(IEnumerable<DataRow> rows, DataTable table)
    {
        var ordinalIndex = FindColumnIndex(LowerCaseColumnNames(table),
            new[] { "ordinal", "position" }, new[] { "ordinal" }, new[] { "position" });

        return ordinalIndex == -1
            ? rows.ToArray()
            : rows.OrderBy(row => ToOrdinal(row.GetValue(ordinalIndex))).ToArray();
    }

    private static int ToOrdinal(object? value)
    {
        try
        {
            return value == null ? 0 : Convert.ToInt32(value);
        }
        catch (Exception)
        {
            return 0;
        }
    }

    private static string[] NamesIn(IEnumerable<DataRow> rows, int nameIndex)
    {
        return rows.Select(row => Convert.ToString(row.GetValue(nameIndex)) ?? string.Empty)
            .Where(name => !name.IsNullOrWhiteSpace())
            .ToArray();
    }

    private static string[] DistinctNamesIn(IEnumerable<DataRow> rows, int nameIndex)
    {
        var names = new List<string>();
        foreach (var name in NamesIn(rows, nameIndex))
        {
            if (!names.Any(existing => string.Equals(existing, name, StringComparison.OrdinalIgnoreCase)))
            {
                names.Add(name);
            }
        }

        return names.ToArray();
    }

    private static bool IsOfKind(DataRow row, int typeColumnIndex, string kind)
    {
        return typeColumnIndex != -1 &&
               (Convert.ToString(row.GetValue(typeColumnIndex)) ?? string.Empty)
               .ToLowerInvariant().Contains(kind);
    }

    /// <summary>
    /// Maps a provider type name onto a CLR type by reversing <see cref="IDatabaseModelTypes"/>, the
    /// same table the library uses to emit DDL. Names the model does not know - and providers that
    /// report something other than a name - come back as <see cref="object"/>.
    /// </summary>
    private static Type MapToClrType(object? providerType, IDatabaseModelTypes types)
    {
        if (providerType is Type type)
        {
            return type;
        }

        var name = NormalizeTypeName(Convert.ToString(providerType));
        if (name.Length == 0)
        {
            return typeof(object);
        }

        return BuildProviderTypeMap(types).TryGetValue(name, out var mapped) ? mapped : typeof(object);
    }

    private static Dictionary<string, Type> BuildProviderTypeMap(IDatabaseModelTypes types)
    {
        // Several CLR types share one database type name - SQLite spells every integral type
        // INTEGER and every floating type REAL - so the entries are written most-expected-last and
        // the last writer wins the name. That is what makes SQLite INTEGER come back as long rather
        // than as bool, while SQL Server smallint still comes back as short.
        var map = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);

        void Add(string? databaseType, Type clrType)
        {
            var name = NormalizeTypeName(databaseType);
            if (name.Length > 0)
            {
                map[name] = clrType;
            }
        }

        Add(types.Variant, typeof(object));
        Add(types.Guid, typeof(Guid));
        Add(types.Image, typeof(byte[]));
        Add(types.Binary, typeof(byte[]));
        Add(types.VarBinary, typeof(byte[]));
        Add(types.Char, typeof(string));
        Add(types.VarChar, typeof(string));
        Add(types.Text, typeof(string));
        Add(types.DateTimeOffset, typeof(DateTimeOffset));
        Add(types.DateTime, typeof(DateTime));
        Add(types.Bool, typeof(bool));
        Add(types.Byte, typeof(byte));
        Add(types.SByte, typeof(sbyte));
        Add(types.UInt16, typeof(ushort));
        Add(types.UInt32, typeof(uint));
        Add(types.UInt64, typeof(ulong));
        Add(types.Int16, typeof(short));
        Add(types.Int32, typeof(int));
        Add(types.Int64, typeof(long));
        Add(types.Single, typeof(float));
        Add(types.Decimal, typeof(decimal));
        Add(types.Double, typeof(double));

        return map;
    }

    private static string NormalizeTypeName(string? databaseType)
    {
        if (databaseType.IsNullOrWhiteSpace())
        {
            return string.Empty;
        }

        var name = databaseType!.Trim();
        var parenthesis = name.IndexOf('(');
        if (parenthesis >= 0)
        {
            name = name.Substring(0, parenthesis);
        }

        return name.Trim();
    }
}
