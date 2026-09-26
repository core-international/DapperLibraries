using DapperLibrary.Configuration;
using DapperLibrary.Paradox.DbContexts;
using Paradox.Data.ParadoxClient;

namespace DapperLibrary.Paradox.Tests;

/// <summary>
/// A private, throwaway Paradox "database": a temp directory whose .DB files are the tables.
/// </summary>
internal sealed class ParadoxDirectory : IDisposable
{
    public const string ConnectionStringName = "ParadoxConnectionString";

    public string Path { get; } =
        System.IO.Path.Combine(System.IO.Path.GetTempPath(), "dapper-paradox-tests", Guid.NewGuid().ToString("N"));

    public ParadoxDirectory()
    {
        Directory.CreateDirectory(Path);
    }

    public string ConnectionString => "Data Source=" + Path;

    public ParadoxDapperContext CreateContext()
    {
        return new ParadoxDapperContext(new DapperConnectionStringSettings(ConnectionStringName,
            ConnectionString, typeof(ParadoxConnection).Namespace));
    }

    public ParadoxConnection OpenConnection()
    {
        var connection = new ParadoxConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    public object? Scalar(string sql)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        var value = command.ExecuteScalar();
        return value == DBNull.Value ? null : value;
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(Path))
            {
                Directory.Delete(Path, true);
            }
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
