using System.Data;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Data.Context;

public static class DapperContextCommandBehaviorContainerExtension
{
    public static void CloseConnectionOnDispose(this DapperContext dapperContext)
    {
        dapperContext.CommandBehaviorContainer.CommandBehavior = CommandBehavior.Default;
    }

    public static void CloseConnectionOnReaderClose(this DapperContext dapperContext)
    {
        dapperContext.CommandBehaviorContainer.CommandBehavior = CommandBehavior.CloseConnection;
    }
}