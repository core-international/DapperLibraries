#pragma warning disable

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using DapperLibrary.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Data.Manipulation;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.Model;
using NSubstitute;
using Xunit;

#pragma warning disable 1998

namespace DapperLibrary.Tests.Extensions.DbContexts.Data
{
    public class MissingColumnsExtensionTests
    {
        [Fact]
        public void AddMissingColumns_ShouldInferAndAddVariousTypes()
        {
            // Arrange
            var table = new DataTable("TestTable");
            // initially all columns are string typed (simulating incoming data)
            table.Columns.Add("BoolCol", typeof(string));
            table.Columns.Add("IntCol", typeof(string));
            table.Columns.Add("LongCol", typeof(string));
            table.Columns.Add("DecimalCol", typeof(string));
            table.Columns.Add("DateCol", typeof(string));
            table.Columns.Add("StringCol", typeof(string));

            // add rows with representative values for each column
            var row1 = table.NewRow();
            row1["BoolCol"] = "true";
            row1["IntCol"] = "1";
            row1["LongCol"] = "2147483648"; // forces long
            row1["DecimalCol"] = "12.5";
            row1["DateCol"] = "2024-01-01";
            row1["StringCol"] = "abc";
            table.Rows.Add(row1);

            var row2 = table.NewRow();
            row2["BoolCol"] = "false";
            row2["IntCol"] = "42";
            row2["LongCol"] = "-9223372036854775808";
            row2["DecimalCol"] = "3.14159";
            row2["DateCol"] = "2025-12-31";
            row2["StringCol"] = new string('x', 51); // forces rounding to 100
            table.Rows.Add(row2);

            // Fake context configured so Schema reports no existing columns -> all are missing
            var fake = new FakeDapperContext();
            fake.SchemaColumnNames["TestTable"] = Array.Empty<string>();

            // Act
            table = fake.AddMissingColumns(table);

            // Assert
            // Verify that GetDbTypeFromType was invoked for each column and the inferred CLR types
            Assert.Equal(typeof(bool), table.Columns["BoolCol"].DataType);

            Assert.Equal(typeof(int), table.Columns["IntCol"].DataType);

            Assert.Equal(typeof(long), table.Columns["LongCol"].DataType);

            Assert.Equal(typeof(decimal), table.Columns["DecimalCol"].DataType);

            Assert.Equal(typeof(DateTime), table.Columns["DateCol"].DataType);

            Assert.Equal(typeof(string), table.Columns["StringCol"].DataType);

            // Also verify string MaxLength was set to rounded value (100)
            Assert.Equal(100, table.Columns["StringCol"].MaxLength);
        }

        private class FakeDapperContext : IDapperContext
        {
            // Captured info when GetDbTypeFromType is called
            public Dictionary<string, Type> CapturedColumns { get; } = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);
            public Dictionary<string, int> CapturedMaxLengths { get; } = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            public Dictionary<string, string[]> SchemaColumnNames { get; } = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

            public FakeDapperContext()
            {
                Schema = new FakeSchema(this);
                Operations = this;
            }

            // Implemented methods/properties used by MissingColumnsExtension
            public ICustomConnection this[string connectionStringToRead]
            {
                get => throw new NotImplementedException();
                set => throw new NotImplementedException();
            }

            public ISchema Schema { get; }
            public event EventHandler? Disposed;
            public IDapperOperations Operations { get; }

            // AddMissingColumns extension calls database.AddColumn which internally calls GetDbTypeFromType(column)
            // We implement this method to capture the inferred DataType from the DataColumn.
            public string GetDbTypeFromType(DataColumn column)
            {
                // record column metadata
                CapturedColumns[column.ColumnName] = column.DataType;
                CapturedMaxLengths[column.ColumnName] = column.MaxLength;

                // return a dummy sql type string
                if (column.DataType == typeof(int)) return "INT";
                if (column.DataType == typeof(long)) return "BIGINT";
                if (column.DataType == typeof(bool)) return "BIT";
                if (column.DataType == typeof(decimal)) return "DECIMAL(18, 2)";
                if (column.DataType == typeof(DateTime)) return "DATETIME";
                if (column.DataType == typeof(string)) return column.MaxLength <= 0 ? "TEXT" : $"VARCHAR({Math.Max(1, column.MaxLength)})";
                return "VARBINARY(MAX)";
            }

            // Enclose identifiers used by AddColumn extension
            public string EncloseInIdentifiers(string value)
            {
                return $"[{value}]";
            }

            // SetData is called by AddColumn; capture the SQL for diagnostics if needed
            public List<string> ExecutedSql { get; } = new List<string>();
            public int SetData(string? commandText, params object?[] values)
            {
                if (commandText != null) ExecutedSql.Add(commandText);
                return 0;
            }

            // All other interface members can be stubbed out or throw where not expected to be invoked in this test
            public int? CommandTimeout { get; set; }
            public bool PauseExecution { get; set; }
            public string ConnectionStringToRead { get; set; }
            public IDatabaseModel DatabaseModel => Substitute.For<IDatabaseModel>();
            public bool ThrowExceptions { get; set; }
            public Exception? Exception { get; set; }
            public IEnumerable<DbConnection> AllocatedConnections => Enumerable.Empty<DbConnection>();
            public bool ConvertNamesToUpperCase { get; set; }
            public CloseConnection CloseConnection { get; set; }
            public DbTransaction BeginTransaction() => throw new NotImplementedException();
            public void CloseConnectionAssociatedWithDataReader(DbDataReader firstDataReader) => throw new NotImplementedException();
            public void CommitTransaction() => throw new NotImplementedException();
            public void RollbackTransaction() => throw new NotImplementedException();
            public void CleanCacheForTable(string? tableName) => throw new NotImplementedException();
            public event CancelEventHandler? BeforeSaveTable;
            public event EventHandler<CommandDumpArgs>? CommandDumped;

            public void Dispose() { }

            // IDapperOperations implementations (only SetData overload above is used)
            public IEnumerable<T> Query<T>(string? commandText, params object[] values) => throw new NotImplementedException();
            public Task<IEnumerable<T>?> QueryAsync<T>(string? commandText, params object[] values) => throw new NotImplementedException();
            public T QueryFirstOrDefault<T>(string? commandText, params object[] values) => throw new NotImplementedException();
            public Task<T?> QueryFirstOrDefaultAsync<T>(string? commandText, params object[] values) => throw new NotImplementedException();
            public T QuerySingle<T>(string? commandText, params object[] values) => throw new NotImplementedException();
            public Task<T> QuerySingleAsync<T>(string? commandText, params object[] values) => throw new NotImplementedException();

            public Task<int> DeleteAsync<T>(T value, string? tableName = null)
            {
                throw new NotImplementedException();
            }

            public int DeleteEnumerable<T>(IEnumerable<T> values, string? tableName = null) => throw new NotImplementedException();
            public Task<int> DeleteEnumerableAsync<T>(IEnumerable<T> values, string? tableName = null) => throw new NotImplementedException();
            public int SaveEnumerable<T>(IEnumerable<T> values, string? tableName = null) => throw new NotImplementedException();
            public Task<int> SaveEnumerableAsync<T>(IEnumerable<T> values, string? tableName = null) => throw new NotImplementedException();
            public int SaveEnumerableUsingCommandText<T>(IEnumerable<T> values, string commandText, object? parameters, string? tableName = null) => throw new NotImplementedException();
            public Task<int> SaveEnumerableUsingCommandTextAsync<T>(IEnumerable<T> values, string commandText, object? parameters, string? tableName = null) => throw new NotImplementedException();

            public IEnumerable<T> Query<T>(string? commandText, CommandType commandType, params object[] values) => throw new NotImplementedException();
            public Task<IEnumerable<T>?> QueryAsync<T>(string? commandText, CommandType commandType, params object[] values) => throw new NotImplementedException();
            public T QueryFirstOrDefault<T>(string? commandText, CommandType commandType, params object[] values) => throw new NotImplementedException();
            public Task<T?> QueryFirstOrDefaultAsync<T>(string? commandText, CommandType commandType, params object[] values) => throw new NotImplementedException();
            public T QuerySingle<T>(string? commandText, CommandType commandType, params object[] values) => throw new NotImplementedException();
            public Task<T?> QuerySingleAsync<T>(string? commandText, CommandType commandType, params object[] values) => throw new NotImplementedException();

            public int SaveDataTable(DataTable? dataTable, bool logSavedRows = false, ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues, EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null) => throw new NotImplementedException();
            public int SaveDataTable(DataTable? table, IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable, bool addDateSuffix = false) => throw new NotImplementedException();
            public Task<int> SaveDataTableAsync(DataTable? dataTable, bool logSavedRows = false, ConflictOption conflictOption = ConflictOption.CompareAllSearchableValues, EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null) => throw new NotImplementedException();
            public Task<int> SaveDataTableAsync(DataTable? table, IRowPreProcessor? rowPreProcessor, int primaryKeySize, bool emptyTable, bool addDateSuffix = false) => throw new NotImplementedException();

            public DbDataReader GetDataReader(string? commandText, params object?[] values) => throw new NotImplementedException();
            public Task<DbDataReader?> GetDataReaderAsync(string? commandText, params object?[] values) => throw new NotImplementedException();
            public DbDataReader GetDataReader(string? commandText, CommandType commandType, params object?[] values) => throw new NotImplementedException();
            public Task<DbDataReader?> GetDataReaderAsync(string? commandText, CommandType commandType, params object?[] values) => throw new NotImplementedException();

            public DataSet GetDataSet(string? commandText, params object?[]? values) => throw new NotImplementedException();
            public Task<DataSet?> GetDataSetAsync(string? commandText, params object?[] values) => throw new NotImplementedException();
            public DataSet GetDataSet(string? commandText, CommandType commandType, params object[] values) => throw new NotImplementedException();
            public Task<DataSet?> GetDataSetAsync(string? commandText, CommandType commandType, params object[] values) => throw new NotImplementedException();

            public DataTable GetDataTable(string? commandText, params object?[] values) => throw new NotImplementedException();
            public Task<DataTable?> GetDataTableAsync(string? commandText, params object?[] values) => throw new NotImplementedException();
            public DataTable GetDataTable(string? commandText, CommandType commandType, params object[] values) => throw new NotImplementedException();
            public Task<DataTable?> GetDataTableAsync(string? commandText, CommandType commandType, params object[] values) => throw new NotImplementedException();

            public T GetScalar<T>(string? commandText, params object?[] values) => throw new NotImplementedException();
            public Task<T?> GetScalarAsync<T>(string? commandText, params object?[] values) => throw new NotImplementedException();
            public T GetScalar<T>(string? commandText, CommandType commandType, params object?[] values) => throw new NotImplementedException();
            public Task<T?> GetScalarAsync<T>(string? commandText, CommandType commandType, params object?[] values) => throw new NotImplementedException();
            public int Delete<T>(T value, string? tableName = null)
            {
                throw new NotImplementedException();
            }

            public DataColumnCollection GetTableColumnsFromDb(DataTable? dataTable) => throw new NotImplementedException();
            public Task<DataColumnCollection?> GetTableColumnsFromDbAsync(DataTable? dataTable) => throw new NotImplementedException();

            public int Save<T>(T value, string? tableName = null) => throw new NotImplementedException();
            public Task<int> SaveAsync<T>(T value, string? tableName = null) => throw new NotImplementedException();

            public int SetData(string? commandText, CommandType commandType, params object?[] values) => SetData(commandText, values);
            public Task<int> SetDataAsync(string? commandText, params object?[] values) => throw new NotImplementedException();
            public Task<int> SetDataAsync(string? commandText, CommandType commandType, params object?[] values) => throw new NotImplementedException();

            public SqlMapper.GridReader QueryMultiple(string? commandText, params object[] values) => throw new NotImplementedException();
            public Task<SqlMapper.GridReader> QueryMultipleAsync(string? commandText, params object[] values) => throw new NotImplementedException();

            // Inner fake schema implementation
            private class FakeSchema : ISchema
            {
                private readonly FakeDapperContext _ctx;
                public FakeSchema(FakeDapperContext ctx) => _ctx = ctx;
                public ColumnNames ColumnNames => new ColumnNamesForFake(_ctx);
                public IdentityColumnIndex IdentityColumnIndex => throw new NotImplementedException();
                public IdentityColumn IdentityColumn => throw new NotImplementedException();
                public PrimaryKeyColumnNames PrimaryKeyColumnNames => throw new NotImplementedException();
                public SchemaTableTypes SchemaTableTypes => throw new NotImplementedException();
                public UniqueKeyColumnNames UniqueKeyColumnNames => throw new NotImplementedException();
                public AllowDbNull AllowDbNull => throw new NotImplementedException();
                public ColumnOrdinal ColumnOrdinal => throw new NotImplementedException();
                public ColumnSize ColumnSize => throw new NotImplementedException();
                public ColumnType ColumnType => throw new NotImplementedException();
                public NumericPrecision NumericPrecision => throw new NotImplementedException();
                public NumericScale NumericScale => throw new NotImplementedException();
                public ProviderType ProviderType { get; set; }
                public string[] TableNames => throw new NotImplementedException();
                public string[] ViewNames => throw new NotImplementedException();
                public string[] ProcedureNames => throw new NotImplementedException();
                public IndexNames IndexNames => throw new NotImplementedException();
                public ViewColumnNames ViewColumnNames => throw new NotImplementedException();
                public IndexColumnNames IndexColumnNames => throw new NotImplementedException();
                public ParameterNames ParameterNames => throw new NotImplementedException();
                public ParameterTypes ParameterTypes => throw new NotImplementedException();

                private class ColumnNamesForFake : ColumnNames
                {
                    private readonly FakeDapperContext _ctx;
                    public ColumnNamesForFake(FakeDapperContext ctx) : base((DapperContext)MockedSqlDapperContext.GetInstance())
                    {
                        _ctx = ctx;
                    }

                    public override string[] this[string tableName] =>
                        _ctx.SchemaColumnNames.TryGetValue(tableName ?? string.Empty, out var arr) ? arr : Array.Empty<string>();
                }
            }
        }
    }
}
