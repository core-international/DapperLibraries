#if NETSTANDARD
using Microsoft.Data.SqlClient;
using System.Data;
#elif NET461
extern alias ms;

using SqlDbType =ms::System.Data.SqlDbType;
#else
using System.Data;
#endif
using System;
using System.Data.Odbc;
using System.Data.OleDb;
using System.Globalization;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Data.Helpers;

internal class DatabaseTypesHelper
{
    private readonly DapperContext _database;

    public DatabaseTypesHelper(DapperContext dataBase)
    {
        _database = dataBase;
    }

    public string MaxLength
    {
        get
        {
            switch (_database.Factory.ProviderType.Namespace)
            {
                case Mapping.StandardProviders.Odbc:
                    return "1000";

                case Mapping.StandardProviders.OleDb:
                    return "1000";

                case Mapping.StandardProviders.SqlClient:
                    return "MAX";

            }

            return _database.DatabaseModel.Max;
        }
    }

    public string GuidType
    {
        get
        {
            switch (_database.Factory.ProviderType.Namespace)
            {
                case Mapping.StandardProviders.Odbc:
                    return $"{FixedStringType}({32})";

                case Mapping.StandardProviders.OleDb:
                    return $"{FixedStringType}({32})";

                case Mapping.StandardProviders.SqlClient:
                    return SqlDbType.UniqueIdentifier.ToString();
            }

            return _database.DatabaseModel.GuidType;
        }
    }

    public Enum? BoolType
    {
        get
        {
            if (Mapping.StandardProviders.StandardBoolType(out var boolType, _database))
            {
                return boolType;
            }

            return _database.DatabaseModel.BoolType!;
        }
    }

    public Enum? DateType
    {
        get
        {
            if (Mapping.StandardProviders.StandardDateTime(out var dateType, _database))
            {
                return dateType;
            }

            return _database.DatabaseModel.DateType!;
        }
    }

    public string? DateTimeOffsetType
    {
        get
        {
            if (Mapping.StandardProviders.StandardDateTimeOffset(out var dateType, _database))
            {
                return dateType;
            }

            return _database.DatabaseModel.DateTimeOffsetType!;
        }
    }

    public Enum? DecimalType
    {
        get
        {
            if (Mapping.StandardProviders.StandardDecimal(out var decimalType, _database))
            {
                return decimalType;
            }

            return _database.DatabaseModel.DecimalTypeEnum!;
        }
    }

    public Enum? DoubleType
    {
        get
        {
            if (Mapping.StandardProviders.StandardDouble(out var doubleType, _database))
            {
                return doubleType;
            }

            return _database.DatabaseModel.DoubleTypeEnum!;
        }
    }

    public Enum? FixedStringType
    {
        get
        {
            if (Mapping.StandardProviders.StandardChar(out var fixedStringType, _database))
            {
                return fixedStringType;
            }

            return _database.DatabaseModel.FixedStringType!;
        }
    }

    public Enum? IntType
    {
        get
        {
            if (Mapping.StandardProviders.StandardInteger(out var intType, _database))
            {
                return intType;
            }

            return _database.DatabaseModel.IntTypeEnum!;
        }
    }

    public Enum? LongType
    {
        get
        {
            if (Mapping.StandardProviders.StandardBigInt(out var longType, _database))
            {
                return longType;
            }

            return _database.DatabaseModel.LongType!;
        }
    }

    public Enum ShortType
    {
        get
        {
            switch (_database.Factory.ProviderType.Namespace)
            {
                case Mapping.StandardProviders.Odbc:
                    return OdbcType.SmallInt;

                case Mapping.StandardProviders.OleDb:
                    return OleDbType.SmallInt;

                case Mapping.StandardProviders.SqlClient:
                    return SqlDbType.SmallInt;
            }

            return _database.DatabaseModel.ShortType!;
        }
    }

    public Enum? SingleType
    {
        get
        {
            if (Mapping.StandardProviders.StandardSingle(out var singleType, _database))
            {
                return singleType;
            }

            return _database.DatabaseModel.SingleTypeEnum!;
        }
    }

    public Enum? StringType
    {
        get
        {
            if (Mapping.StandardProviders.StandardVarChar(out var stringType, _database))
            {
                return stringType;
            }

            return _database.DatabaseModel.StringType!;
        }
    }

    public Enum? TinyIntType
    {
        get
        {
            if (Mapping.StandardProviders.StandardTinyInt(out var tinyIntType, _database))
            {
                return tinyIntType;
            }

            return _database.DatabaseModel.TinyIntType!;
        }
    }

    public Enum? VariantType
    {
        get
        {
            if (Mapping.StandardProviders.StandardBinary(out var variantType, _database))
            {
                return variantType;
            }

            return _database.DatabaseModel.VariantType!;
        }
    }

    public Enum? CastValueToCorrectDatabaseType(int value)
    {
        if (Mapping.StandardProviders.StandardCastValueToCorrectDatabaseType(value, out var @enum, _database))
        {
            return @enum;
        }

        return
            (Enum)
            Enum.Parse(
                _database.DatabaseModel.ShortType!.GetType(),
                value.ToString(CultureInfo.InvariantCulture));
    }

    public Enum? DotNetToDbType(Type valueType, out bool requiresSerialize, out string? dateTimeOffsetType)
    {
        Enum? returnValue;
        (new DatabaseTypesHelper(_database)).DotNetToDbTypeInternal(valueType,
            out requiresSerialize,
            out returnValue, out dateTimeOffsetType);
        return returnValue;
    }

    public void DotNetToDbTypeInternal(Type valueType, out bool requiresSerialize, out Enum? returnValue, out string? dateTimeOffsetType)
    {
        requiresSerialize = false;
        returnValue = default;
        dateTimeOffsetType = string.Empty;
        var databaseTypes = (new DatabaseTypesHelper(_database));
        if (valueType.FullName == typeof(bool).FullName)
        {
            returnValue = databaseTypes.BoolType;
        }
        else if (valueType.FullName == typeof(byte).FullName)
        {
            returnValue = databaseTypes.TinyIntType;
        }
        else if (valueType.FullName == typeof(decimal).FullName)
        {
            returnValue = databaseTypes.DecimalType;
        }
        else if (valueType.FullName == typeof(DateTimeOffset).FullName)
        {
            dateTimeOffsetType = databaseTypes.DateTimeOffsetType;
            returnValue = _database.DatabaseModel.DateTimeOffsetEnum;
        }
        else if (valueType.FullName == typeof(DateTime).FullName)
        {
            returnValue = databaseTypes.DateType;
        }
        else if (valueType.FullName == typeof(double).FullName)
        {
            returnValue = databaseTypes.DoubleType;
        }
        else if (valueType.FullName == typeof(bool).FullName)
        {
            returnValue = databaseTypes.BoolType;
        }
        else if (valueType.FullName == typeof(byte).FullName)
        {
            returnValue = databaseTypes.TinyIntType;
        }
        else if (valueType.FullName == typeof(short).FullName)
        {
            returnValue = databaseTypes.TinyIntType;
        }
        else if (valueType.FullName != typeof(int).FullName)
        {
            if (valueType.FullName == typeof(long).FullName)
            {
                returnValue = databaseTypes.LongType;
            }
            else if (valueType.FullName == typeof(float).FullName)
            {
                returnValue = databaseTypes.SingleType;
            }
            else if (valueType.FullName == typeof(Type).FullName)
            {
                returnValue = databaseTypes.StringType;
            }
            else if (valueType.FullName == typeof(System.Drawing.Color).FullName)
            {
                returnValue = databaseTypes.StringType;
            }
            else if (valueType.IsSubclassOf(typeof(Enum)))
            {
                returnValue = databaseTypes.StringType;
            }
            else if (valueType.FullName == typeof(string).FullName)
            {
                returnValue = databaseTypes.StringType;
            }
            else
            {
                requiresSerialize = true;
            }
        }
        else
        {
            returnValue = databaseTypes.IntType;
        }
    }
}