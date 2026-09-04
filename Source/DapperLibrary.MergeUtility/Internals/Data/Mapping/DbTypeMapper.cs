using DapperLibrary.Interfaces.Data;

namespace DapperLibrary.Data.Mapping;

internal static class DbTypeMapper
{
    public static IDbTypeMapper Instance { get; } = new DbTypeMapperInternal();
}