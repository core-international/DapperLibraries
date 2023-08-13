using DapperLibrary.DbContexts;
using DapperLibrary.SqlServer;

namespace DapperLibrary.Installation.Tests.Internals;

internal class TestDapperContext : DapperContext
{
    public TestDapperContext() : base(new SqlProviderFactory())
    {

    }
}