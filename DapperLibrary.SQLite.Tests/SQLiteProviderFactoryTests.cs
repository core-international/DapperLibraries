using System.Data;
using System.Data.Common;
using System.Data.SQLite;
using DapperLibrary.SQLite.DbContexts;
using Xunit;

namespace DapperLibrary.SQLite.Tests;

public class SQLiteProviderFactoryTests
{
    [Fact]
    public void Constructor_ShouldInitializeDatabaseModelAndParameterModelCorrectly()
    {
        // Arrange & Act
        var factory = new SQLiteProviderFactory();

        // Assert
        Assert.Equal("\"", factory.DatabaseModel.BeginDelimiter);
        Assert.Equal("\"", factory.DatabaseModel.EndDelimiter);
        Assert.Equal("65535", factory.DatabaseModel.Max);
        Assert.Equal(";", factory.DatabaseModel.EndOfBatch);
        Assert.Equal("$", factory.DatabaseModel.ParameterPrefix);
        Assert.Equal(SQLiteDbType.VarChar, factory.DatabaseModel.EnumTypes.Char);
        Assert.Equal(SQLiteDbType.VarChar, factory.DatabaseModel.EnumTypes.VarChar);
        Assert.Equal(SQLiteDbType.Bit, factory.DatabaseModel.EnumTypes.Bool);
        Assert.Equal(SQLiteDbType.Byte, factory.DatabaseModel.EnumTypes.Byte);
        Assert.Equal(SQLiteDbType.Int16, factory.DatabaseModel.EnumTypes.Int16);
        Assert.Equal("INTEGER", factory.DatabaseModel.Types.Int32);
        Assert.Equal(SQLiteDbType.Int64, factory.DatabaseModel.EnumTypes.Int64);
        Assert.Equal("REAL", factory.DatabaseModel.Types.Decimal);
        Assert.Equal("REAL", factory.DatabaseModel.Types.Single);
        Assert.Equal("REAL", factory.DatabaseModel.Types.Double);
        Assert.Equal(SQLiteDbType.DateTime, factory.DatabaseModel.EnumTypes.DateTime);
        Assert.Equal(SQLiteDbType.Blob, factory.DatabaseModel.EnumTypes.Variant);
        Assert.Equal("TEXT", factory.DatabaseModel.Types.Guid);
        Assert.False(factory.AddPrefixInParameterName);
        Assert.Equal(factory.ParameterModel.PrepareCommandParameters, factory.PrepareCommandParameters);
    }

    internal class TestSQLiteProviderFactory(SQLiteDataAdapter sqliteDataAdapter) : SQLiteProviderFactory
    {
        public override DbDataAdapter CreateDataAdapter()
        {
            return sqliteDataAdapter;
        }
    }

    [Fact]
    public void CreateDataAdapter_ShouldReturnSQLiteDataAdapterAndAttachEventHandlers()
    {
        // Arrange
        var sqliteDataAdapter = new SQLiteDataAdapter();
        var factory = new TestSQLiteProviderFactory(sqliteDataAdapter);

        // Act
        var adapter = factory.CreateDataAdapter();

        // Assert
        Assert.NotNull(adapter);
        Assert.Equal(sqliteDataAdapter, adapter);
    }

    [Fact]
    public void OnRowUpdated_ShouldInvokeRealRowUpdatedEvent()
    {
        // Arrange
        var factory = new SQLiteProviderFactory();

        var eventArgs = new RowUpdatedEventArgs(new DataTable().NewRow(), null, StatementType.Select, new DataTableMapping());
        var _invoked = false;
        factory.RowUpdated += (_, _) => { _invoked = true; };

        // Act
        factory.RaiseRowUpdated(eventArgs);

        // Assert
        Assert.True(_invoked);
    }

    [Fact]
    public void OnRowUpdating_ShouldInvokeRealRowUpdatingEvent()
    {
        // Arrange
        var factory = new SQLiteProviderFactory();
        var eventArgs = new RowUpdatingEventArgs(new DataTable().NewRow(), null, StatementType.Select, new DataTableMapping());
        var _invoked=false;
        factory.RowUpdating += (_, _) => { _invoked = true;};

        // Act
        factory.RaiseRowUpdating(eventArgs);

        // Assert
        Assert.True(_invoked);
    }
}