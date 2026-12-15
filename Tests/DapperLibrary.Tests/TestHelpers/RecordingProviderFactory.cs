using System.Data;
using System.Data.Common;
using DapperLibrary.Configuration;
using DapperLibrary.DbContexts;
using DapperLibrary.SqlServer.DbContexts;
using DapperLibrary.Tests.Internals;

#pragma warning disable CS8765

namespace DapperLibrary.Tests.TestHelpers;

/// <summary>An in-memory provider that records the commands a context sends.</summary>
internal sealed class RecordingProviderFactory : DbProviderFactory
{
    public List<RecordedCommand> Commands { get; } = new();

    public RecordedCommand Last => Commands[Commands.Count - 1];

    public override DbConnection CreateConnection() => new RecordingConnection(this);

    public override DbCommand CreateCommand() => new RecordingCommand(this);

    public override DbParameter CreateParameter() => new FakeDbParameter();

    /// <summary>Creates a context over this provider, after letting the caller configure its factory.</summary>
    public DapperContext CreateContext(Action<TestProviderFactory>? configure = null)
    {
        // A real model: the test model leaves the names a statement is checked against null.
        var factory = new TestProviderFactory(this) { CreateDatabaseModel = () => new SqlDatabaseModel() };
        configure?.Invoke(factory);
        return new DapperContext(factory,
            new DapperConnectionStringSettings("Recording", "Data Source=recording", "Recording"),
            new DapperConfigurationManager("Recording"));
    }

    private sealed class RecordingConnection(RecordingProviderFactory owner) : DbConnection
    {
        private ConnectionState _state = ConnectionState.Closed;

        public override string ConnectionString { get; set; } = string.Empty;
        public override string Database => string.Empty;
        public override string DataSource => string.Empty;
        public override string ServerVersion => string.Empty;
        public override ConnectionState State => _state;

        public override void ChangeDatabase(string databaseName) { }
        public override void Close() => _state = ConnectionState.Closed;
        public override void Open() => _state = ConnectionState.Open;

        protected override DbTransaction BeginDbTransaction(IsolationLevel isolationLevel) =>
            throw new NotSupportedException();

        protected override DbCommand CreateDbCommand() => new RecordingCommand(owner) { Connection = this };
    }

    private sealed class RecordingCommand(RecordingProviderFactory owner) : FakeDbCommand
    {
        public override CommandType CommandType { get; set; } = CommandType.Text;

        /// <summary>The switch Oracle's command exposes; found by name, as the library looks for it.</summary>
        public bool BindByName { get; set; }

        public override int ExecuteNonQuery()
        {
            Record();
            return 1;
        }

        public override object? ExecuteScalar()
        {
            Record();
            return null;
        }

        protected override DbDataReader ExecuteDbDataReader(CommandBehavior behavior)
        {
            Record();
            return new DataTable().CreateDataReader();
        }

        private void Record()
        {
            // An output parameter reports the name it was bound under, so a test can tell which
            // value it was copied back to.
            foreach (DbParameter parameter in Parameters)
            {
                if (parameter.Direction != ParameterDirection.Input)
                {
                    parameter.Value = "out";
                }
            }

            owner.Commands.Add(new RecordedCommand(CommandType, CommandText,
                Parameters.Cast<DbParameter>().Select(p => p.ParameterName).ToArray(),
                Parameters.Cast<DbParameter>().Select(p => p.Value).ToArray(), BindByName));
        }
    }
}

internal sealed class RecordedCommand(CommandType type, string text, string[] names, object?[] values,
    bool bindByName)
{
    public bool BindByName { get; } = bindByName;
    public CommandType Type { get; } = type;
    public string Text { get; } = text;
    public string[] Names { get; } = names;
    public object?[] Values { get; } = values;
}
