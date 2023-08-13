using System.Data;
using DapperLibrary.DbContexts;
using Xunit;

namespace DapperLibrary.Test.DbContexts;

public class DatabaseModelTests
{
    [Fact]
    public void Properties_Have_Default_Values_When_Not_Set()
    {
        // Arrange
        var model = new DatabaseModel();

        // Assert
        Assert.Equal("[", model.BeginDelimiter);
        Assert.Equal("]", model.EndDelimiter);
        Assert.Equal("GO", model.EndOfStatement);
        Assert.Equal("@", model.ParameterPrefix);
        Assert.True(model.AddIndex);
        Assert.Equal("decimal(18, 6)", model.DecimalType);
        Assert.Equal("tinyint", model.TinyInt);
        Assert.Equal("double", model.DoubleType);
        Assert.Equal(" single", model.SingleType);
        Assert.Equal(" uniqueidentifier", model.UniqueIdentifier);
        Assert.Equal("nvarchar({0})", model.VarCharType);
        Assert.Equal("nchar({0})", model.CharType);
        Assert.Equal("varbinary({0})", model.VarBinary);
        Assert.Equal("nvarchar(MAX)", model.TextType);
        Assert.Equal("datetime", model.DateTimeType);
        Assert.Equal("bigint", model.BigIntType);
        Assert.Equal("int", model.IntType);
        Assert.Equal("smallint", model.SmallIntType);
        Assert.Equal("bit", model.BitType);
        Assert.Equal("MAX", model.Max);
        Assert.False(model.ConvertNamesToUpperCase);
        Assert.Null(model.BoolType);
        Assert.Null(model.DateType);
        Assert.Null(model.DateTimeOffsetType);
        Assert.Null(model.DateTimeOffsetEnum);
        Assert.Null(model.ShortType);
        Assert.Null(model.VariantType);
        Assert.Null(model.TinyIntType);
        Assert.Null(model.StringType);
        Assert.Null(model.SingleTypeEnum);
        Assert.Null(model.LongType);
        Assert.Null(model.IntTypeEnum);
        Assert.Null(model.FixedStringType);
        Assert.Null(model.DoubleTypeEnum);
        Assert.Null(model.DecimalTypeEnum);
        Assert.Null(model.FormatDatetimeAsString);
    }

    [Fact]
    public void Properties_Can_Be_Set()
    {
        // Arrange
        var model = new DatabaseModel
        {
            // Act
            BeginDelimiter = "(",
            EndDelimiter = ")",
            EndOfStatement = ";",
            ParameterPrefix = ":",
            AddIndex = false,
            DecimalType = "decimal(10, 2)",
            TinyInt = "smallint",
            DoubleType = "numeric",
            SingleType = "float",
            UniqueIdentifier = "guid",
            VarCharType = "varchar({0})",
            CharType = "char({0})",
            VarBinary = "varbinary",
            TextType = "text",
            DateTimeType = "timestamp",
            BigIntType = "bigint",
            IntType = "integer",
            SmallIntType = "smallint",
            BitType = "boolean",
            Max = "UPPER",
            ConvertNamesToUpperCase = true,
            BoolType = DbType.Boolean,
            DateType = DbType.Date,
            DateTimeOffsetType = "timestamp with time zone",
            DateTimeOffsetEnum = DbType.DateTimeOffset,
            ShortType = DbType.Int16,
            VariantType = DbType.Object,
            TinyIntType = DbType.Byte,
            StringType = DbType.String,
            SingleTypeEnum = DbType.Single,
            LongType = DbType.Int64,
            IntTypeEnum = DbType.Int32,
            FixedStringType = DbType.AnsiStringFixedLength,
            DoubleTypeEnum = DbType.Double,
            DecimalTypeEnum = DbType.Decimal,
            FormatDatetimeAsString = dateTime => dateTime.ToString("yyyy-MM-dd")
        };

        // Assert
        Assert.Equal("(", model.BeginDelimiter);
        Assert.Equal(")", model.EndDelimiter);
        Assert.Equal(";", model.EndOfStatement);
        Assert.Equal(":", model.ParameterPrefix);
        Assert.False(model.AddIndex);
        Assert.Equal("decimal(10, 2)", model.DecimalType);
        Assert.Equal("smallint", model.TinyInt);
        Assert.Equal("numeric", model.DoubleType);
        Assert.Equal("float", model.SingleType);
        Assert.Equal("guid", model.UniqueIdentifier);
        Assert.Equal("varchar({0})", model.VarCharType);
        Assert.Equal("char({0})", model.CharType);
        Assert.Equal("varbinary", model.VarBinary);
        Assert.Equal("text", model.TextType);
        Assert.Equal("timestamp", model.DateTimeType);
        Assert.Equal("bigint", model.BigIntType);
        Assert.Equal("integer", model.IntType);
        Assert.Equal("smallint", model.SmallIntType);
        Assert.Equal("boolean", model.BitType);
        Assert.Equal("UPPER", model.Max);
        Assert.True(model.ConvertNamesToUpperCase);
        Assert.Equal(DbType.Boolean, model.BoolType);
        Assert.Equal(DbType.Date, model.DateType);
        Assert.Equal("timestamp with time zone", model.DateTimeOffsetType);
        Assert.Equal(DbType.DateTimeOffset, model.DateTimeOffsetEnum);
        Assert.Equal(DbType.Int16, model.ShortType);
        Assert.Equal(DbType.Object, model.VariantType);
        Assert.Equal(DbType.Byte, model.TinyIntType);
        Assert.Equal(DbType.String, model.StringType);
        Assert.Equal(DbType.Single, model.SingleTypeEnum);
        Assert.Equal(DbType.Int64, model.LongType);
        Assert.Equal(DbType.Int32, model.IntTypeEnum);
        Assert.Equal(DbType.AnsiStringFixedLength, model.FixedStringType);
        Assert.Equal(DbType.Double, model.DoubleTypeEnum);
        Assert.Equal(DbType.Decimal, model.DecimalTypeEnum);
        Assert.NotNull(model.FormatDatetimeAsString);
    }
}