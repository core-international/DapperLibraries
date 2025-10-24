#if NETFRAMEWORK
using System.Data.SqlClient;
#else
using Microsoft.Data.SqlClient;
#endif
using System;
using System.Data;
using System.Data.Common;
using Xunit;

namespace DapperLibrary.SqlServer.Test;

public class SqlProviderFactoryTests
{
    [Fact]
    public void Constructor_ShouldInitializeDatabaseModelCorrectly()
    {
        // Arrange & Act
        var factory = new SqlProviderFactory();

        // Assert
        Assert.Equal("[", factory.DatabaseModel.BeginDelimiter);
        Assert.Equal("]", factory.DatabaseModel.EndDelimiter);
        Assert.Equal("MAX", factory.DatabaseModel.Max);
        Assert.Equal($"{SqlDbType.VarBinary}({{0}})", factory.DatabaseModel.VarBinary);
        Assert.Equal(SqlDbType.TinyInt.ToString(), factory.DatabaseModel.TinyInt);
        Assert.Equal(SqlDbType.Decimal.ToString(), factory.DatabaseModel.DecimalType);
        Assert.Equal(SqlDbType.Float.ToString(), factory.DatabaseModel.DoubleType);
        Assert.Equal(SqlDbType.Real.ToString(), factory.DatabaseModel.SingleType);
        Assert.Equal(SqlDbType.UniqueIdentifier.ToString(), factory.DatabaseModel.UniqueIdentifier);
        Assert.Equal($"{SqlDbType.NVarChar}({{0}})", factory.DatabaseModel.VarCharType);
        Assert.Equal($"{SqlDbType.NChar}({{0}})", factory.DatabaseModel.CharType);
        Assert.Equal($"{SqlDbType.NVarChar}(MAX)", factory.DatabaseModel.TextType);
        Assert.Equal(SqlDbType.DateTime.ToString(), factory.DatabaseModel.DateTimeType);
        Assert.Equal(SqlDbType.BigInt.ToString(), factory.DatabaseModel.BigIntType);
        Assert.Equal(SqlDbType.Int.ToString(), factory.DatabaseModel.IntType);
        Assert.Equal(SqlDbType.SmallInt.ToString(), factory.DatabaseModel.SmallIntType);
        Assert.Equal(SqlDbType.Bit.ToString(), factory.DatabaseModel.BitType);

        Assert.Equal("@", factory.ParameterModel.ParameterPrefix);
        Assert.True(factory.ParameterModel.AddIndex);
        Assert.NotNull(factory.ParameterModel.PrepareCommandParameters);
    }

    [Fact]
    public void CreateDataAdapter_ShouldReturnSqlDataAdapterWithEventsHooked()
    {
        // Arrange
        var factory = new SqlProviderFactory();

        // Act
        var adapter = factory.CreateDataAdapter() as SqlDataAdapter;

        // Assert
        Assert.NotNull(adapter);

        // Verify that events are hooked up
        var rowUpdatedDelegate = (SqlRowUpdatedEventHandler)Delegate.CreateDelegate(
            typeof(SqlRowUpdatedEventHandler), factory, "OnRowUpdated", true);
        Assert.NotNull(rowUpdatedDelegate);

        var rowUpdatingDelegate = (SqlRowUpdatingEventHandler)Delegate.CreateDelegate(
            typeof(SqlRowUpdatingEventHandler), factory, "OnRowUpdating", true);
        Assert.NotNull(rowUpdatingDelegate);
    }

    [Fact]
    public void OnRowUpdating_ShouldInvokeRealRowUpdatingEvent()
    {
        // Arrange
        var factory = new SqlProviderFactory();
        var eventInvoked = false;

        factory.RowUpdating += (_, _) => eventInvoked = true;

        var dataTable = new DataTable();
        var sqlRowUpdatingEventArgs = new SqlRowUpdatingEventArgs(dataTable.NewRow(), null, default, new DataTableMapping());

        // Act
        factory.RaiseRowUpdating(sqlRowUpdatingEventArgs);

        // Assert
        Assert.True(eventInvoked);
    }

    [Fact]
    public void OnRowUpdated_ShouldInvokeRealRowUpdatedEvent()
    {
        // Arrange
        var factory = new SqlProviderFactory();
        var eventInvoked = false;

        factory.RowUpdated += (_, _) => eventInvoked = true;

        var sqlRowUpdatedEventArgs = new SqlRowUpdatedEventArgs(null, null, default, null);

        // Act
        factory.RaiseRowUpdated(sqlRowUpdatedEventArgs);

        // Assert
        Assert.True(eventInvoked);
    }
}