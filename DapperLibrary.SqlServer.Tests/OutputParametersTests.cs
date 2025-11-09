using System.Data;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.SqlServer.Tests.Properties;
using Xunit;

#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace DapperLibrary.SqlServer.Tests;

[Collection("Non-Parallel Collection")]
public class OutputParametersTests
{
    [Fact]
    public void TestDapperScalarParameters()
    {
        using var context = MockedSqlDapperContext.GetInstance();
        var parameters = new object[] { 1, 0 };
        context.Operations.GetScalar<int>(@"select {1:[OutputVal]:out,Int32} = {0}", parameters);
        Assert.Equal(1, parameters[1]);
    }

    [Fact]
    public void TestDapperScalarParametersWithSp()
    {
        using var context = MockedSqlDapperContext.GetInstance();
        context.Operations.SetData(Resources.EchoData);
        var parameters = new object[] { 1, 0 };
        context.Operations.GetScalar<int>(@"EXEC dbo.EchoValue 
                                             @InputValue = {0},
                                             @OutputValue = {1:out,Int32} OUTPUT;", parameters);
        Assert.Equal(1, parameters[1]);
    }

    [Fact]
    public void TestDapperScalarParametersWithCommandTypeAndSp()
    {
        using var context = MockedSqlDapperContext.GetInstance();
        context.Operations.SetData(Resources.EchoData);
        var parameters = new object[] { 1, 0 };
        context.Operations.GetScalar<int>(@"dbo.EchoValue 
                                             {0:[InputValue]},
                                             {1:[OutputValue]:out,Int32} OUTPUT;", CommandType.StoredProcedure, parameters);
        Assert.Equal(1, parameters[1]);
    }

    [Fact]
    public void TestDapperScalarParametersWithCommandTypeReturnValueAndSp()
    {
        using var context = MockedSqlDapperContext.GetInstance();
        context.Operations.SetData(Resources.EchoData);
        var parameters = new object[] { 1, 0, -1 };
        context.Operations.GetScalar<int>(@"{2:ret}=dbo.EchoValue 
                                             {0:[InputValue]},
                                             {1:[OutputValue]:out,Int32} OUTPUT;", CommandType.StoredProcedure, parameters);
        Assert.Equal(1, parameters[1]);
        Assert.Equal(0, parameters[2]);
    }

    [Fact]
    public void TestDapperOutputParameters()
    {
        using var context = MockedSqlDapperContext.GetInstance();
        context.Operations.SetData(Resources.EchoData);
        var parameters = new object[] { 1, 0 };
        context.Operations.Query<int>("EchoValue {1:[OutputValue]:out,Int32}, {0:[InputValue]}", CommandType.StoredProcedure, parameters);
        Assert.Equal(1, parameters[1]);
    }

    [Fact]
    public void TestDapperOutputParametersCommandTypeText()
    {
        using var context = MockedSqlDapperContext.GetInstance();
        context.Operations.SetData(Resources.EchoData);
        var parameters = new object[] { 1, 0 };
        context.Operations.Query<int>("EXEC EchoValue {1:[OutputValue]:out,Int32}, {0:[InputValue]}", parameters);
        Assert.Equal(1, parameters[1]);
    }

    [Fact]
    public void TestDapperOutputParametersAndReturnValue()
    {
        using var context = MockedSqlDapperContext.GetInstance();
        context.Operations.SetData(Resources.EchoData);
        var parameters = new object[] { 1, 0, -1 };
        context.Operations.Query<int>("{2:ret} = EchoValue {1:[OutputValue]:out,Int32}, {0:[InputValue]}", CommandType.StoredProcedure, parameters);
        Assert.Equal(1, parameters[1]);
        Assert.Equal(0, parameters[2]);
    }
}