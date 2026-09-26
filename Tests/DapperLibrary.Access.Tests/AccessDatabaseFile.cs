using Access.Data.AccessClient;
using DapperLibrary.Access.DbContexts;
using DapperLibrary.Configuration;

namespace DapperLibrary.Access.Tests;

/// <summary>A private, throwaway .accdb created by the managed provider itself.</summary>
internal sealed class AccessDatabaseFile : IDisposable
{
    public const string ConnectionStringName = "AccessConnectionString";

    private readonly string _directory =
        System.IO.Path.Combine(System.IO.Path.GetTempPath(), "dapper-access-tests", Guid.NewGuid().ToString("N"));

    public AccessDatabaseFile()
    {
        Directory.CreateDirectory(_directory);
        Path = System.IO.Path.Combine(_directory, "Test.accdb");
        AccessConnection.CreateDatabase(Path);
    }

    public string Path { get; }

    public string ConnectionString => "Data Source=" + Path;

    public AccessDapperContext CreateContext()
    {
        return new AccessDapperContext(new DapperConnectionStringSettings(ConnectionStringName,
            ConnectionString, typeof(AccessConnection).Namespace));
    }

    public AccessConnection OpenConnection()
    {
        var connection = new AccessConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    public void Execute(string sql)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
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
            if (Directory.Exists(_directory))
            {
                Directory.Delete(_directory, true);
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
