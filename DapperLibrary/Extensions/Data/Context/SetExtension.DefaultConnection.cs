using System.Threading.Tasks;
using DapperLibrary.DbContexts;
#if NETSTANDARD || NET45 || NET40

#else
using ILogger = LoggerLibrary.Interfaces.ILogger;
#endif

namespace DapperLibrary.Extensions.Data.Context;

/// <summary>
///     SetExtension class.
/// </summary>
public static partial class SetExtension
{
    /// <summary>
    ///     Executes the non query.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>System.Int32.</returns>
    public static int SetData(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        return dapperContext.SetDataWithConnection(dapperContext.ConnectionStringToRead,
            commandText, values);
    }

    /// <summary>
    ///     Sets the data asynchronous.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>Task&lt;System.Int32&gt;.</returns>
    public static Task<int> SetDataAsync(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        return dapperContext.SetDataWithConnectionAsync(dapperContext.ConnectionStringToRead,
            commandText, values);
    }
}