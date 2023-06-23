using DapperLibrary.Internals.Interfaces.Data;

namespace DapperLibrary.Internals.Data.Mapping;

internal static class DbTypeMapper
{
    public static IDbTypeMapper Instance { get; } = new DbTypeMapperInternal();
}