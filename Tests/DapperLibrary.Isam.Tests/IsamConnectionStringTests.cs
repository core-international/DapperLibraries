using Isam.Data.IsamClient;
using Xunit;

namespace DapperLibrary.Isam.Tests;

public class IsamConnectionStringTests
{
    [Fact]
    public void ForIsamName_WritesTheDataSourceAndTheIsamName()
    {
        var connectionString = IsamConnectionString.ForIsamName(@"C:\Data\Tables", "dBASE IV");

        var builder = new IsamConnectionStringBuilder(connectionString);
        Assert.Equal(@"C:\Data\Tables", builder.DataSource);
        Assert.Equal("dBASE IV;", builder.ExtendedProperties);

        // Format reports the typed keyword only. An ISAM name in Extended Properties leaves it Unspecified:
        // the connection works the format out from the name when it opens.
        Assert.Equal(IsamFormat.Unspecified, builder.Format);
    }

    [Fact]
    public void ForIsamName_DoesNotDoubleTheTrailingSemicolon()
    {
        Assert.Equal(
            IsamConnectionString.ForIsamName(@"C:\Data", "dBASE IV"),
            IsamConnectionString.ForIsamName(@"C:\Data", "dBASE IV;"));
    }

    [Fact]
    public void ForIsamName_KeepsSettingsThatFollowTheName()
    {
        var connectionString = IsamConnectionString.ForIsamName(@"C:\Data", "Text;FMT=Delimited(;)");

        // One trailing semicolon, as Jet writes an ISAM name; the settings after the name are untouched.
        Assert.Equal("Text;FMT=Delimited(;);", new IsamConnectionStringBuilder(connectionString).ExtendedProperties);
    }

    [Fact]
    public void ForFormat_WritesTheTypedFormatKeyword()
    {
        var connectionString = IsamConnectionString.ForFormat(@"C:\Data\page.html", IsamFormat.Html);

        var builder = new IsamConnectionStringBuilder(connectionString);
        Assert.Equal(@"C:\Data\page.html", builder.DataSource);
        Assert.Equal(IsamFormat.Html, builder.Format);
    }

    /// <summary>
    /// The reason this goes through the provider's builder rather than concatenation: a data source holding the
    /// separator has to come back out whole.
    /// </summary>
    [Fact]
    public void ADataSourceHoldingASemicolon_SurvivesTheRoundTrip()
    {
        var path = @"C:\Data\odd;name";

        var connectionString = IsamConnectionString.ForFormat(path, IsamFormat.Lotus);

        Assert.Equal(path, new IsamConnectionStringBuilder(connectionString).DataSource);
    }

    [Fact]
    public void Configure_RunsLastSoACallerCanOverrideWhatTheFormatSet()
    {
        var connectionString = IsamConnectionString.ForIsamName(@"C:\Data", "dBASE IV",
            builder =>
            {
                builder.ReadOnly = true;
                builder.ExtendedProperties = "dBASE III;";
            });

        var builder = new IsamConnectionStringBuilder(connectionString);
        Assert.True(builder.ReadOnly);
        Assert.Equal("dBASE III;", builder.ExtendedProperties);
    }

    [Fact]
    public void ForFormat_RefusesUnspecified()
    {
        Assert.Throws<ArgumentException>(() => IsamConnectionString.ForFormat(@"C:\Data", IsamFormat.Unspecified));
    }

    [Fact]
    public void AMissingDataSource_IsRefused()
    {
        Assert.Throws<ArgumentNullException>(() => IsamConnectionString.ForIsamName("", "dBASE IV"));
        Assert.Throws<ArgumentNullException>(() => IsamConnectionString.ForFormat(null!, IsamFormat.Lotus));
    }
}
