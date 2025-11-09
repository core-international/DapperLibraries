#if NETFRAMEWORK
using System.Data.SqlClient;
#else
using Microsoft.Data.SqlClient;
#endif
using System;
using System.Data;
using System.Data.Common;
using Xunit;

namespace DapperLibrary.SqlServer.Tests;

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
        Assert.Equal($"{SqlDbType.VarBinary}({{0}})".ToLower(), factory.DatabaseModel.Types.VarBinary);
        Assert.Equal(nameof(SqlDbType.TinyInt).ToLower(), factory.DatabaseModel.Types.Byte);
        Assert.Equal($"{nameof(SqlDbType.Decimal).ToLower()}", factory.DatabaseModel.Types.Decimal);
        Assert.Equal(nameof(SqlDbType.Float).ToLower(), factory.DatabaseModel.Types.Double);
        Assert.Equal(nameof(SqlDbType.Real).ToLower(), factory.DatabaseModel.Types.Single);
        Assert.Equal(nameof(SqlDbType.UniqueIdentifier).ToLower(), factory.DatabaseModel.Types.Guid);
        Assert.Equal($"{SqlDbType.NVarChar}({{0}})".ToLower(), factory.DatabaseModel.Types.VarChar);
        Assert.Equal($"{SqlDbType.NChar}({{0}})".ToLower(), factory.DatabaseModel.Types.Char);
        Assert.Equal($"{nameof(SqlDbType.NVarChar).ToLower()}(MAX)", factory.DatabaseModel.Types.Text);
        Assert.Equal(nameof(SqlDbType.DateTime).ToLower(), factory.DatabaseModel.Types.DateTime);
        Assert.Equal(nameof(SqlDbType.BigInt).ToLower(), factory.DatabaseModel.Types.Int64);
        Assert.Equal(nameof(SqlDbType.Int).ToLower(), factory.DatabaseModel.Types.Int32);
        Assert.Equal(nameof(SqlDbType.SmallInt).ToLower(), factory.DatabaseModel.Types.Int16);
        Assert.Equal(nameof(SqlDbType.Bit).ToLower(), factory.DatabaseModel.Types.Bool);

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