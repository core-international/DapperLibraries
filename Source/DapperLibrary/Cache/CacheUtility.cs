namespace DapperLibrary.Cache;

public static class CacheUtility
{
    public static ICaching Instance { get; } = new Caching();
    public static int DefaultCacheTimeInMinutes { get; set; } = 10;

    /// <summary>
    /// Marker carried by every cache key holding a schema listing - table, view, procedure, index
    /// and parameter names, and the raw provider metadata collections they are read from. The keys
    /// are qualified by connection string, so DDL paths evict them by containment rather than
    /// having to reconstruct the connection string that produced them.
    /// </summary>
    internal const string SchemaListingCacheKeyMarker = "_SchemaListing_";

    /// <summary>
    /// Drops every cached schema listing. Called from the DDL paths: a create or drop changes what
    /// the database contains, and a listing that outlived it would be wrong rather than merely stale.
    /// </summary>
    internal static void RemoveSchemaListingsFromCache()
    {
        Instance.RemoveValueFromCacheContaining(SchemaListingCacheKeyMarker);
    }
}