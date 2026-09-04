namespace DapperLibrary.DbContexts;

public static class AsStringExtension
{
    public static string ValueAsString(this IDapperContext database, object? value)
    {
        return AsStringExtensionInternal.ValueAsString(database, value);
    }
}