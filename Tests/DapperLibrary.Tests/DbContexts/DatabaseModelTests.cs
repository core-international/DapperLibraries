using System.Data;
using DapperLibrary.SqlServer.DbContexts;
using DapperLibrary.Tests.Internals;
using Xunit;

namespace DapperLibrary.Tests.DbContexts;

public class DatabaseModelTests
{
    [Fact]
    public void Properties_Have_Default_Values_When_Not_Set()
    {
        // Arrange
        var model = new SqlDatabaseModel();

        // Assert
        Assert.Equal("[", model.BeginDelimiter);
        Assert.Equal("]", model.EndDelimiter);
        Assert.Equal(";", model.EndOfStatement);
        Assert.Equal("@", model.ParameterPrefix);
        Assert.True(model.AddIndex);
        Assert.Equal("decimal", model.Types.Decimal);
        Assert.Equal("tinyint", model.Types.Byte);
        Assert.Equal("float", model.Types.Double);
        Assert.Equal("real", model.Types.Single);
        Assert.Equal("uniqueidentifier", model.Types.Guid);
        Assert.Equal("nvarchar({0})", model.Types.VarChar);
        Assert.Equal("nchar({0})", model.Types.Char);
        Assert.Equal("varbinary({0})", model.Types.VarBinary);
        Assert.Equal("nvarchar(MAX)", model.Types.Text);
        Assert.Equal("datetime", model.Types.DateTime);
        Assert.Equal("bigint", model.Types.Int64);
        Assert.Equal("int", model.Types.Int32);
        Assert.Equal("smallint", model.Types.Int16);
        Assert.Equal("bit", model.Types.Bool);
        Assert.Equal("MAX", model.Max);
        Assert.False(model.ConvertNamesToUpperCase);
        Assert.NotNull(model.EnumTypes.Bool);
        Assert.NotNull(model.EnumTypes.DateTime);
        Assert.NotNull(model.Types.DateTimeOffset);
        Assert.NotNull(model.EnumTypes.DateTimeOffset);
        Assert.NotNull(model.EnumTypes.Int16);
        Assert.NotNull(model.EnumTypes.Variant);
        Assert.NotNull(model.EnumTypes.Byte);
        Assert.NotNull(model.EnumTypes.VarChar);
        Assert.NotNull(model.EnumTypes.Single);
        Assert.NotNull(model.EnumTypes.Int64);
        Assert.NotNull(model.EnumTypes.Int32);
        Assert.NotNull(model.EnumTypes.Char);
        Assert.NotNull(model.EnumTypes.Double);
        Assert.NotNull(model.EnumTypes.Decimal);
        Assert.NotNull(model.FormatDatetimeAsString);
    }

    [Fact]
    public void Properties_Can_Be_Set()
    {
        // Arrange
        var model = new TestDatabaseModel
        {
            // Act
            BeginDelimiter = "(",
            EndDelimiter = ")",
            EndOfStatement = ";",
            ParameterPrefix = ":",
            AddIndex = false,
            Max = "UPPER",
            ConvertNamesToUpperCase = true,
            FormatDatetimeAsString = dateTime => dateTime.ToString("yyyy-MM-dd")
        };
        var databaseModelTypes = (TestDatabaseModelTypes)model.Types;
        databaseModelTypes.Decimal = "decimal(10, 2)";
        databaseModelTypes.Byte = "smallint";
        databaseModelTypes.Double = "numeric";
        databaseModelTypes.Single = "float";
        databaseModelTypes.Guid = "guid";
        databaseModelTypes.VarChar = "varchar({0})";
        databaseModelTypes.Char = "char({0})";
        databaseModelTypes.VarBinary = "varbinary";
        databaseModelTypes.Text = "text";
        databaseModelTypes.DateTime = "timestamp";
        databaseModelTypes.Int64 = "bigint";
        databaseModelTypes.Int32 = "integer";
        databaseModelTypes.Int16 = "smallint";
        databaseModelTypes.Bool = "boolean";
        var databaseEnumTypes = (TestDatabaseEnumTypes)model.EnumTypes;
        databaseEnumTypes.Bool = DbType.Boolean;
        databaseEnumTypes.DateTime = DbType.Date;
        databaseModelTypes.DateTimeOffset = "timestamp with time zone";
        databaseEnumTypes.DateTimeOffset = DbType.DateTimeOffset;
        databaseEnumTypes.Int16 = DbType.Int16;
        databaseEnumTypes.Variant = DbType.Object;
        databaseEnumTypes.Byte = DbType.Byte;
        databaseEnumTypes.VarChar = DbType.String;
        databaseEnumTypes.Single = DbType.Single;
        databaseEnumTypes.Int64 = DbType.Int64;
        databaseEnumTypes.Int32 = DbType.Int32;
        databaseEnumTypes.Char = DbType.AnsiStringFixedLength;
        databaseEnumTypes.Double = DbType.Double;
        databaseEnumTypes.Decimal = DbType.Decimal;

        // Assert
        Assert.Equal("(", model.BeginDelimiter);
        Assert.Equal(")", model.EndDelimiter);
        Assert.Equal(";", model.EndOfStatement);
        Assert.Equal(":", model.ParameterPrefix);
        Assert.False(model.AddIndex);
        Assert.Equal("decimal(10, 2)", databaseModelTypes.Decimal);
        Assert.Equal("smallint", databaseModelTypes.Byte);
        Assert.Equal("numeric", databaseModelTypes.Double);
        Assert.Equal("float", databaseModelTypes.Single);
        Assert.Equal("guid", databaseModelTypes.Guid);
        Assert.Equal("varchar({0})", databaseModelTypes.VarChar);
        Assert.Equal("char({0})", databaseModelTypes.Char);
        Assert.Equal("varbinary", databaseModelTypes.VarBinary);
        Assert.Equal("text", databaseModelTypes.Text);
        Assert.Equal("timestamp", databaseModelTypes.DateTime);
        Assert.Equal("bigint", databaseModelTypes.Int64);
        Assert.Equal("integer", databaseModelTypes.Int32);
        Assert.Equal("smallint", databaseModelTypes.Int16);
        Assert.Equal("boolean", databaseModelTypes.Bool);
        Assert.Equal("UPPER", model.Max);
        Assert.True(model.ConvertNamesToUpperCase);
        Assert.Equal(DbType.Boolean, databaseEnumTypes.Bool);
        Assert.Equal(DbType.Date, databaseEnumTypes.DateTime);
        Assert.Equal("timestamp with time zone", databaseModelTypes.DateTimeOffset);
        Assert.Equal(DbType.DateTimeOffset, databaseEnumTypes.DateTimeOffset);
        Assert.Equal(DbType.Int16, databaseEnumTypes.Int16);
        Assert.Equal(DbType.Object, databaseEnumTypes.Variant);
        Assert.Equal(DbType.Byte, databaseEnumTypes.Byte);
        Assert.Equal(DbType.String, databaseEnumTypes.VarChar);
        Assert.Equal(DbType.Single, databaseEnumTypes.Single);
        Assert.Equal(DbType.Int64, databaseEnumTypes.Int64);
        Assert.Equal(DbType.Int32, databaseEnumTypes.Int32);
        Assert.Equal(DbType.AnsiStringFixedLength, databaseEnumTypes.Char);
        Assert.Equal(DbType.Double, databaseEnumTypes.Double);
        Assert.Equal(DbType.Decimal, databaseEnumTypes.Decimal);
        Assert.NotNull(model.FormatDatetimeAsString);
    }
}