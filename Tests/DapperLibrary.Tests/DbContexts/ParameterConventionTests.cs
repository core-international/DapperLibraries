using System.Data;
using DapperLibrary.Data.Statements;
using DapperLibrary.DbContexts;
using DapperLibrary.Tests.TestHelpers;
using Xunit;

namespace DapperLibrary.Tests.DbContexts;

/// <summary>The context prepares commands with the conventions its provider factory configured.</summary>
[Collection("Non-Parallel Collection")]
public class ParameterConventionTests
{
    private static DapperContext Oracle(RecordingProviderFactory provider) =>
        provider.CreateContext(f => f.ParameterModel.ParameterPrefix = ":");

    private static DapperContext Positional(RecordingProviderFactory provider) =>
        provider.CreateContext(f =>
        {
            f.ParameterModel.ParameterPrefix = "?";
            f.ParameterModel.AddIndex = false;
        });

    [Fact]
    public void AnUnconfiguredFactory_KeepsTheAtPrefix()
    {
        var provider = new RecordingProviderFactory();
        using var context = provider.CreateContext();

        context.Operations.SetData("UPDATE T SET A = {0}", 1);

        Assert.Equal("UPDATE T SET A = @Par0", provider.Last.Text);
        Assert.False(provider.Last.BindByName);
    }

    [Fact]
    public void TheFactoryPrefix_IsUsed()
    {
        var provider = new RecordingProviderFactory();
        using var context = Oracle(provider);

        context.Operations.SetData("UPDATE T SET A = {1} WHERE B = {0}", "b", "a");

        Assert.Equal("UPDATE T SET A = :Par1 WHERE B = :Par0", provider.Last.Text);
        Assert.Equal(new[] { ":Par0", ":Par1" }, provider.Last.Names);

        // Parameters are added in index order, so they have to be bound by name.
        Assert.True(provider.Last.BindByName);
    }

    [Fact]
    public void AProcedureWithGeneratedNames_KeepsPositionalBinding()
    {
        var provider = new RecordingProviderFactory();
        using var context = Oracle(provider);

        context.Operations.SetData("MyProc {0}", CommandType.StoredProcedure, "a");

        Assert.Equal("MyProc", provider.Last.Text);
        Assert.False(provider.Last.BindByName);
    }

    [Fact]
    public void APositionalProvider_GetsOneMarkerPerOccurrence_InTextOrder()
    {
        var provider = new RecordingProviderFactory();
        using var context = Positional(provider);

        context.Operations.SetData("UPDATE T SET A = {1} WHERE B = {0} AND C = {1}", "b", "a");

        Assert.Equal("UPDATE T SET A = ? WHERE B = ? AND C = ?", provider.Last.Text);
        Assert.Equal(new object?[] { "a", "b", "a" }, provider.Last.Values);
    }

    [Fact]
    public void APositionalProcedure_CopiesItsOutputValuesBackByIndex()
    {
        var provider = new RecordingProviderFactory();
        using var context = Positional(provider);
        var values = new object?[] { "in", null };

        context.Operations.SetData("{1:ret} = MyProc {0}", CommandType.StoredProcedure, values);

        Assert.Equal("MyProc", provider.Last.Text);
        Assert.Equal(new[] { "Par1", "Par0" }, provider.Last.Names);
        Assert.Equal("in", values[0]);
        Assert.Equal("out", values[1]);
    }

    [Fact]
    public void PrepareDynamicParameters_FollowsTheTextForAPositionalProvider()
    {
        using var context = Positional(new RecordingProviderFactory());

        var (text, parameters, _, names) = context.ParameterModel.PrepareDynamicParameters(context,
            "SELECT {1}, {0}, {1}", "zero", "one");

        Assert.Equal("SELECT ?, ?, ?", text);
        Assert.Equal(new[] { "Par1", "Par0", "Par1_2" }, parameters.ParameterNames.ToArray());
        Assert.Equal(new[] { "Par0", "Par1" }, names);
    }

    [Fact]
    public void GeneratedSaveStatements_KeepTheirNamesForAPositionalProvider()
    {
        using var context = Positional(new RecordingProviderFactory());

        var text = new CreateStatement(context).CreateInsert(context.DatabaseModel, "T",
            new[] { "Name" }, new[] { false }, out _);

        Assert.EndsWith("values (@Name)", text);
    }
}
