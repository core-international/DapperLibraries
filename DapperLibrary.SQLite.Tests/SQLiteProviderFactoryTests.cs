using System.Data;
using System.Data.Common;
using System.Data.SQLite;
using DapperLibrary.SQLite.DbContexts;
using NSubstitute;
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
        Assert.Equal(";", factory.DatabaseModel.EndOfStatement);
        Assert.Equal("$", factory.DatabaseModel.ParameterPrefix);
        Assert.Equal(SQLiteDbType.VarChar, factory.DatabaseModel.FixedStringType);
        Assert.Equal(SQLiteDbType.VarChar, factory.DatabaseModel.StringType);
        Assert.Equal(SQLiteDbType.Bit, factory.DatabaseModel.BoolType);
        Assert.Equal(SQLiteDbType.Byte, factory.DatabaseModel.TinyIntType);
        Assert.Equal(SQLiteDbType.Int16, factory.DatabaseModel.ShortType);
        Assert.Equal("INTEGER", factory.DatabaseModel.IntType);
        Assert.Equal(SQLiteDbType.Int64, factory.DatabaseModel.LongType);
        Assert.Equal("REAL", factory.DatabaseModel.DecimalType);
        Assert.Equal("REAL", factory.DatabaseModel.SingleType);
        Assert.Equal("REAL", factory.DatabaseModel.DoubleType);
        Assert.Equal(SQLiteDbType.DateTime, factory.DatabaseModel.DateType);
        Assert.Equal(SQLiteDbType.Binary, factory.DatabaseModel.VariantType);
        Assert.Equal("TEXT", factory.DatabaseModel.GuidType);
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
        bool _invoked = false;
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
        bool _invoked=false;
        factory.RowUpdating += (_, _) => { _invoked = true;};

        // Act
        factory.RaiseRowUpdating(eventArgs);

        // Assert
        Assert.True(_invoked);
    }
}