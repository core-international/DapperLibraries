#if NET461
extern alias ms;
using SqlClientFactory = ms::System.Data.SqlClient.SqlClientFactory;
using SqlDataAdapter = ms::System.Data.SqlClient.SqlDataAdapter;
using SqlDbType = ms::System.Data.SqlDbType;
using IDbCommand = ms::System.Data.IDbCommand;
using DbDataAdapter = ms::System.Data.Common.DbDataAdapter;
using SqlRowUpdatedEventHandler = ms::System.Data.SqlClient.SqlRowUpdatedEventHandler;
#elif NETSTANDARD
using SqlRowUpdatedEventHandler = Microsoft.Data.SqlClient.SqlRowUpdatedEventHandler;
using SqlClientFactory = Microsoft.Data.SqlClient.SqlClientFactory;
using SqlDataAdapter = Microsoft.Data.SqlClient.SqlDataAdapter;
using SqlDbType = System.Data.SqlDbType;
using IDbCommand = System.Data.IDbCommand;
using DbDataAdapter = System.Data.Common.DbDataAdapter;
#else
using SqlClientFactory = System.Data.SqlClient.SqlClientFactory;
using SqlDataAdapter = System.Data.SqlClient.SqlDataAdapter;
using SqlDbType = System.Data.SqlDbType;
using IDbCommand = System.Data.IDbCommand;
using DbDataAdapter = System.Data.Common.DbDataAdapter;
using SqlRowUpdatedEventHandler = System.Data.SqlClient.SqlRowUpdatedEventHandler;
#endif
using System;
using System.Data.Odbc;
using System.Data.OleDb;
using DapperLibrary.Data.Context;
using DapperLibrary.DbContexts;
using DapperLibrary.Model;

namespace DapperLibrary.Data.Mapping;

public static class StandardProviders
{
    public const string Odbc = "System.Data.Odbc";

    public const string OleDb = "System.Data.OleDb";

    public const string SqlClient = "System.Data.SqlClient";

    static StandardProviders()
    {
        GetOdbcCreateTableAsSelectText = (database, tableName, sqlText) =>
            $"SELECT * into {database.EncloseInIdentifiers(tableName)} FROM ({sqlText}) A";
        GetOdbcDropTableIfExistsText = (database, schemaName, tableName) =>
            $"IF EXISTS (SELECT 1 FROM information_schema.tables where table_name='{tableName}' AND table_schema='{(string.IsNullOrEmpty(schemaName) ? "dbo" : schemaName)}') " +
            $"DROP TABLE {database.EncloseInIdentifiers(schemaName)}.{database.EncloseInIdentifiers(tableName)}";
        GetOleDbDropTableIfExistsText = (database, schemaName, tableName) =>
            $"IF EXISTS (SELECT 1 FROM information_schema.tables where table_name='{tableName}' AND table_schema='{(string.IsNullOrEmpty(schemaName) ? "dbo" : schemaName)}') " +
            $"DROP TABLE {database.EncloseInIdentifiers(schemaName)}.{database.EncloseInIdentifiers(tableName)}";
        GetSqlClientCreateTableAsSelectText = (database, tableName, sqlText) =>
            $"SELECT * into {database.EncloseInIdentifiers(tableName)} FROM ({sqlText}) A";
        GetSqlClientDropTableIfExistsText = (database, schemaName, tableName) =>
        {
            schemaName = string.IsNullOrEmpty(schemaName) ? "dbo" : schemaName;
            return
                $"IF EXISTS (SELECT 1 FROM information_schema.tables where table_name='{tableName}' AND table_schema='{schemaName}') " +
                $"DROP TABLE {database.EncloseInIdentifiers(schemaName)}.{database.EncloseInIdentifiers(tableName)}";
        };
        GetOleDbCreateTableAsSelectText = (database, tableName, sqlText) =>
            $"SELECT * into {database.EncloseInIdentifiers(tableName)} FROM ({sqlText}) A";
    }

    public static Func<IDapperContext, string, string, string> GetSqlClientCreateTableAsSelectText { get; set; }

    public static Func<DapperContext, string, string, string> GetOleDbDropTableIfExistsText { get; set; }

    public static Func<DapperContext, string, string, string> GetOdbcDropTableIfExistsText { get; set; }

    public static Func<DapperContext, string, string, string> GetSqlClientDropTableIfExistsText { get; set; }

    public static Func<IDapperContext, string, string, string> GetOleDbCreateTableAsSelectText { get; set; }

    public static Func<IDapperContext, string, string, string> GetOdbcCreateTableAsSelectText { get; set; }

    public static void AddStandardFactories()
    {
        DataAccessProviderFactories.Factories.Add(SqlClient, SqlClientFactory.Instance);
        DataAccessProviderFactories.Factories.Add(OleDb, OleDbFactory.Instance);
        DataAccessProviderFactories.Factories.Add(Odbc, OdbcFactory.Instance);
    }

    public static bool AttachStandardEvents(DbDataAdapter dbDataAdapter, DapperContext dataBaseDataAccess,
        Action<ValueEventArgs<IDbCommand>> onRowUpdated, Action<ValueEventArgs<Exception>> onFillError)
    {
        var b = false;
        if (dataBaseDataAccess.Factory.GetType().Namespace == SqlClient)
        {
            ((SqlDataAdapter)dbDataAdapter).RowUpdated += (_, e) =>
            {
                onRowUpdated(new ValueEventArgs<IDbCommand>(e.Command));
            };
            ((SqlDataAdapter)dbDataAdapter).FillError += (_, e) =>
            {
                onFillError(new ValueEventArgs<Exception>(e.Errors));
            };
            b = true;
        }
        else if (dataBaseDataAccess.Factory.GetType().Namespace == OleDb)
        {
            ((OleDbDataAdapter)dbDataAdapter).RowUpdated += (_, e) =>
            {
                onRowUpdated(new ValueEventArgs<IDbCommand>(e.Command));
            };
            ((OleDbDataAdapter)dbDataAdapter).FillError += (_, e) =>
            {
                onFillError(new ValueEventArgs<Exception>(e.Errors));
            };
            b = true;
        }

        if (dataBaseDataAccess.Factory.GetType().Namespace == Odbc)
        {
            ((OdbcDataAdapter)dbDataAdapter).RowUpdated += (_, e) =>
            {
                onRowUpdated(new ValueEventArgs<IDbCommand>(e.Command));
            };
            ((OdbcDataAdapter)dbDataAdapter).FillError += (_, e) =>
            {
                onFillError(new ValueEventArgs<Exception>(e.Errors));
            };
            b = true;
        }

        return b;
    }

    public static bool GetStandardDataAdapter(DbDataAdapter returnVal, Delegate lowLevelGetterRowUpdated)
    {
        if (returnVal is SqlDataAdapter)
        {
            ((SqlDataAdapter)returnVal).RowUpdated += (SqlRowUpdatedEventHandler)lowLevelGetterRowUpdated;
            return true;
        }

        if (returnVal is OleDbDataAdapter)
        {
            ((OleDbDataAdapter)returnVal).RowUpdated += (OleDbRowUpdatedEventHandler)lowLevelGetterRowUpdated;
            return true;
        }

        if (returnVal is OdbcDataAdapter)
        {
            ((OdbcDataAdapter)returnVal).RowUpdated += (OdbcRowUpdatedEventHandler)lowLevelGetterRowUpdated;
            return true;
        }

        return false;
    }

    public static bool StandardBigInt(out Enum? longType, DapperContext dataBaseDataAccess)
    {
        switch (dataBaseDataAccess.Factory.ProviderType.Namespace)
        {
            case Odbc:
                {
                    longType = OdbcType.BigInt;
                    return true;
                }

            case OleDb:
                {
                    longType = OleDbType.BigInt;
                    return true;
                }

            case SqlClient:
                {
                    longType = SqlDbType.BigInt;
                    return true;
                }
        }

        longType = default;
        return false;
    }

    public static bool StandardBinary(out Enum? variantType, DapperContext dataBaseDataAccess)
    {
        switch (dataBaseDataAccess.Factory.ProviderType.Namespace)
        {
            case Odbc:
                {
                    variantType = OdbcType.Binary;
                    return true;
                }

            case OleDb:
                {
                    variantType = OleDbType.Binary;
                    return true;
                }

            case SqlClient:
                {
                    variantType = SqlDbType.Binary;
                    return true;
                }
        }

        variantType = default;
        return false;
    }

    public static bool StandardBoolType(out Enum? boolType, DapperContext dataBaseDataAccess)
    {
        switch (dataBaseDataAccess.Factory.ProviderType.Namespace)
        {
            case Odbc:
                {
                    boolType = OdbcType.Bit;
                    return true;
                }

            case OleDb:
                {
                    boolType = OleDbType.Boolean;
                    return true;
                }

            case SqlClient:
                {
                    boolType = SqlDbType.Bit;
                    return true;
                }
        }

        boolType = default;
        return false;
    }

    public static bool StandardCastValueToCorrectDatabaseType(int value, out Enum? @enum,
        DapperContext dataBaseDataAccess)
    {
        switch (dataBaseDataAccess.Factory.ProviderType.Namespace)
        {
            case Odbc:
                {
                    @enum = (OdbcType)value;
                    return true;
                }

            case OleDb:
                {
                    @enum = (OleDbType)value;
                    return true;
                }

            case SqlClient:
                {
                    @enum = (SqlDbType)value;
                    return true;
                }
        }

        @enum = default;
        return false;
    }

    public static bool StandardChar(out Enum? fixedStringType, DapperContext dataBaseDataAccess)
    {
        switch (dataBaseDataAccess.Factory.ProviderType.Namespace)
        {
            case Odbc:
                {
                    fixedStringType = OdbcType.Char;
                    return true;
                }

            case OleDb:
                {
                    fixedStringType = OleDbType.Char;
                    return true;
                }

            case SqlClient:
                {
                    fixedStringType = SqlDbType.Char;
                    return true;
                }
        }

        fixedStringType = default;
        return false;
    }

    public static bool StandardDatabaseTypes(string providerName, out Type? type)
    {
        if (providerName == Odbc)
        {
            {
                type = typeof(OdbcType);
                return true;
            }
        }

        if (providerName == OleDb)
        {
            {
                type = typeof(OleDbType);
                return true;
            }
        }

        if (providerName == SqlClient)
        {
            {
                type = typeof(SqlDbType);
                return true;
            }
        }

        type = null;
        return false;
    }

    public static bool StandardDateTime(out Enum? dateType, DapperContext dataBaseDataAccess)
    {
        switch (dataBaseDataAccess.Factory.ProviderType.Namespace)
        {
            case Odbc:
                {
                    dateType = OdbcType.Date;
                    return true;
                }

            case OleDb:
                {
                    dateType = OleDbType.Date;
                    return true;
                }

            case SqlClient:
                {
                    dateType = SqlDbType.DateTime;
                    return true;
                }
        }

        dateType = default;
        return false;
    }

    public static bool StandardDecimal(out Enum? decimalType, DapperContext dataBaseDataAccess)
    {
        switch (dataBaseDataAccess.Factory.ProviderType.Namespace)
        {
            case Odbc:
                {
                    decimalType = OdbcType.Decimal;
                    return true;
                }

            case OleDb:
                {
                    decimalType = OleDbType.Decimal;
                    return true;
                }

            case SqlClient:
                {
                    decimalType = SqlDbType.Decimal;
                    return true;
                }
        }

        decimalType = default;
        return false;
    }

    public static bool StandardDouble(out Enum? doubleType, DapperContext dataBaseDataAccess)
    {
        switch (dataBaseDataAccess.Factory.ProviderType.Namespace)
        {
            case Odbc:
                {
                    doubleType = OdbcType.Double;
                    return true;
                }

            case OleDb:
                {
                    doubleType = OleDbType.Double;
                    return true;
                }

            case SqlClient:
                {
                    doubleType = SqlDbType.Real;
                    return true;
                }
        }

        doubleType = default;
        return false;
    }

    public static bool StandardInteger(out Enum? intType, DapperContext dataBaseDataAccess)
    {
        switch (dataBaseDataAccess.Factory.ProviderType.Namespace)
        {
            case Odbc:
                {
                    intType = OdbcType.Int;
                    return true;
                }

            case OleDb:
                {
                    intType = OleDbType.Integer;
                    return true;
                }

            case SqlClient:
                {
                    intType = SqlDbType.Int;
                    return true;
                }
        }

        intType = default;
        return false;
    }

    public static bool StandardSingle(out Enum? singleType, DapperContext dataBaseDataAccess)
    {
        switch (dataBaseDataAccess.Factory.ProviderType.Namespace)
        {
            case Odbc:
                {
                    singleType = OdbcType.Real;
                    return true;
                }

            case OleDb:
                {
                    singleType = OleDbType.Single;
                    return true;
                }

            case SqlClient:
                {
                    singleType = SqlDbType.Float;
                    return true;
                }
        }

        singleType = default;
        return false;
    }

    public static bool StandardTinyInt(out Enum? tinyIntType, DapperContext dataBaseDataAccess)
    {
        switch (dataBaseDataAccess.Factory.ProviderType.Namespace)
        {
            case Odbc:
                {
                    tinyIntType = OdbcType.TinyInt;
                    return true;
                }

            case OleDb:
                {
                    tinyIntType = OleDbType.TinyInt;
                    return true;
                }

            case SqlClient:
                {
                    tinyIntType = SqlDbType.TinyInt;
                    return true;
                }
        }

        tinyIntType = default;
        return false;
    }

    public static bool StandardVarChar(out Enum? stringType, DapperContext dataBaseDataAccess)
    {
        switch (dataBaseDataAccess.Factory.ProviderType.Namespace)
        {
            case Odbc:
                {
                    stringType = OdbcType.VarChar;
                    return true;
                }

            case OleDb:
                {
                    stringType = OleDbType.VarChar;
                    return true;
                }

            case SqlClient:
                {
                    stringType = SqlDbType.VarChar;
                    return true;
                }
        }

        stringType = default;
        return false;
    }

    public static bool StandardDateTimeOffset(out string? dateTimeOffsetType, DapperContext dataBaseDataAccess)
    {
        switch (dataBaseDataAccess.Factory.ProviderType.Namespace)
        {
            case Odbc:
                {
                    dateTimeOffsetType = nameof(DateTimeOffset);
                    return true;
                }

            case OleDb:
                {
                    dateTimeOffsetType = nameof(DateTimeOffset);
                    return true;
                }

            case SqlClient:
                {
                    dateTimeOffsetType = nameof(DateTimeOffset);
                    return true;
                }
        }

        dateTimeOffsetType = default;
        return false;
    }

}