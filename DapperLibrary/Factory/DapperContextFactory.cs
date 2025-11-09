using DapperLibrary.DbContexts;

namespace DapperLibrary.Factory;

public static class DapperContextFactory
{
    public static IDapperContextFactory Instance { get; } = new DapperContextFactoryInternal();
}