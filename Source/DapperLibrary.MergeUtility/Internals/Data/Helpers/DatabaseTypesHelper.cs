#if NET461
extern alias ms;
using SqlDbType=ms::System.Data.SqlDbType;
#else
using SqlDbType = System.Data.SqlDbType;
#endif
using System;
using System.Drawing;
using System.Globalization;
using DapperLibrary.Data.Mapping;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Data.Helpers;

internal class DatabaseTypesHelper
{
    private readonly IDapperContext _database;
    private readonly StandardProviders standardProviders = new StandardProviders();

    public DatabaseTypesHelper(IDapperContext dataBase)
    {
        _database = dataBase;
    }

    public string MaxLength
    {
        get
        {
            switch (((DapperContext)_database).Factory.ProviderTypeNamespace)
            {
                case StandardProviders.Odbc:
                    return "1000";

                case StandardProviders.OleDb:
                    return "1000";

                case StandardProviders.SqlClient:
                    return "MAX";

            }

            return _database.DatabaseModel.Max;
        }
    }

    public string Guid
    {
        get
        {
            switch (((DapperContext)_database).Factory.ProviderTypeNamespace)
            {
                case StandardProviders.Odbc:
                    return $"{Char}({32})";

                case StandardProviders.OleDb:
                    return $"{Char}({32})";

                case StandardProviders.SqlClient:
                    return nameof(SqlDbType.UniqueIdentifier);
            }

            return _database.DatabaseModel.Types.Guid;
        }
    }

    public Enum? Bool
    {
        get
        {
            if (standardProviders.StandardBoolType(out var boolType, _database))
            {
                return boolType;
            }

            return _database.DatabaseModel.EnumTypes.Bool!;
        }
    }

    public Enum? Date
    {
        get
        {
            if (standardProviders.StandardDateTime(out var dateType, _database))
            {
                return dateType;
            }

            return _database.DatabaseModel.EnumTypes.DateTime!;
        }
    }

    public string? DateTimeOffset
    {
        get
        {
            if (standardProviders.StandardDateTimeOffset(out var dateType, _database))
            {
                return dateType;
            }

            return _database.DatabaseModel.Types.DateTimeOffset;
        }
    }

    public Enum? Byte
    {
        get
        {
            if (standardProviders.StandardBigInt(out var byteType, _database))
            {
                return byteType;
            }

            return _database.DatabaseModel.EnumTypes.Byte!;
        }
    }

    public Enum? Decimal
    {
        get
        {
            if (standardProviders.StandardDecimal(out var decimalType, _database))
            {
                return decimalType;
            }

            return _database.DatabaseModel.EnumTypes.Decimal!;
        }
    }

    public Enum? Double
    {
        get
        {
            if (standardProviders.StandardDouble(out var doubleType, _database))
            {
                return doubleType;
            }

            return _database.DatabaseModel.EnumTypes.Double!;
        }
    }

    public Enum? Char
    {
        get
        {
            if (standardProviders.StandardChar(out var fixedStringType, _database))
            {
                return fixedStringType;
            }

            return _database.DatabaseModel.EnumTypes.Char!;
        }
    }

    public Enum? Int32
    {
        get
        {
            if (standardProviders.StandardInteger(out var intType, _database))
            {
                return intType;
            }

            return _database.DatabaseModel.EnumTypes.Int32!;
        }
    }

    public Enum? Int64
    {
        get
        {
            if (standardProviders.StandardBigInt(out var longType, _database))
            {
                return longType;
            }

            return _database.DatabaseModel.EnumTypes.Int64!;
        }
    }

    public Enum? Single
    {
        get
        {
            if (standardProviders.StandardSingle(out var singleType, _database))
            {
                return singleType;
            }

            return _database.DatabaseModel.EnumTypes.Single!;
        }
    }

    public Enum? VarChar
    {
        get
        {
            if (standardProviders.StandardVarChar(out var stringType, _database))
            {
                return stringType;
            }

            return _database.DatabaseModel.EnumTypes.VarChar!;
        }
    }

    public Enum? Int16
    {
        get
        {
            if (standardProviders.StandardSmallInt(out var smallIntType, _database))
            {
                return smallIntType;
            }

            return _database.DatabaseModel.EnumTypes.Int16!;
        }
    }

    public Enum? VariantType
    {
        get
        {
            if (standardProviders.StandardBinary(out var variantType, _database))
            {
                return variantType;
            }

            return _database.DatabaseModel.EnumTypes.Variant!;
        }
    }

    public Enum? CastValueToCorrectDatabaseType(int value)
    {
        if (standardProviders.StandardCastValueToCorrectDatabaseType(value, out var @enum, _database))
        {
            return @enum;
        }

        return
            (Enum)
            Enum.Parse(
                _database.DatabaseModel.EnumTypes.Int16!.GetType(),
                value.ToString(CultureInfo.InvariantCulture));
    }

    public Enum? DotNetToDbType(Type valueType, out bool requiresSerialize, out string? dateTimeOffsetType)
    {
        new DatabaseTypesHelper(_database).DotNetToDbTypeInternal(valueType,
            out requiresSerialize,
            out var returnValue, out dateTimeOffsetType);
        return returnValue;
    }

    public void DotNetToDbTypeInternal(Type valueType, out bool requiresSerialize, out Enum? returnValue,
        out string? dateTimeOffsetType)
    {
        requiresSerialize = false;
        returnValue = null;
        dateTimeOffsetType = string.Empty;
        var databaseTypes = new DatabaseTypesHelper(_database);
        if (valueType.FullName == typeof(bool).FullName)
        {
            returnValue = databaseTypes.Bool;
        }
        else if (valueType.FullName == typeof(byte).FullName)
        {
            returnValue = databaseTypes.Byte;
        }
        else if (valueType.FullName == typeof(decimal).FullName)
        {
            returnValue = databaseTypes.Decimal;
        }
        else if (valueType.FullName == typeof(DateTimeOffset).FullName)
        {
            dateTimeOffsetType = databaseTypes.DateTimeOffset;
            returnValue = _database.DatabaseModel.EnumTypes.DateTimeOffset;
        }
        else if (valueType.FullName == typeof(DateTime).FullName)
        {
            returnValue = databaseTypes.Date;
        }
        else if (valueType.FullName == typeof(double).FullName)
        {
            returnValue = databaseTypes.Double;
        }
        else if (valueType.FullName == typeof(bool).FullName)
        {
            returnValue = databaseTypes.Bool;
        }
        else if (valueType.FullName == typeof(byte).FullName)
        {
            returnValue = databaseTypes.Int16;
        }
        else if (valueType.FullName == typeof(short).FullName)
        {
            returnValue = databaseTypes.Int16;
        }
        else if (valueType.FullName == typeof(int).FullName)
        {
            returnValue = databaseTypes.Int32;
        }
        else if (valueType.FullName == typeof(long).FullName)
        {
            returnValue = databaseTypes.Int64;
        }
        else if (valueType.FullName == typeof(float).FullName)
        {
            returnValue = databaseTypes.Single;
        }
        else if (valueType.FullName == typeof(Type).FullName)
        {
            returnValue = databaseTypes.VarChar;
        }
        else if (valueType.FullName == typeof(Color).FullName)
        {
            returnValue = databaseTypes.VarChar;
        }
        else if (valueType.IsSubclassOf(typeof(Enum)))
        {
            returnValue = databaseTypes.VarChar;
        }
        else if (valueType.FullName == typeof(string).FullName)
        {
            returnValue = databaseTypes.VarChar;
        }
        else
        {
            requiresSerialize = true;
        }
    }
}