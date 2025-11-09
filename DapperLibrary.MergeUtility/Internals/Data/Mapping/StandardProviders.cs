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
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.Model;

namespace DapperLibrary.Data.Mapping;

public class StandardProviders
{
    public const string Odbc = "System.Data.Odbc";

    public const string OleDb = "System.Data.OleDb";

    public const string SqlClient = "System.Data.SqlClient";

    internal Func<IDapperContext, string, string, string> GetSqlClientCreateTableAsSelectText { get; set; } =
        (database, tableName, sqlText) =>
            $"SELECT * into {database.DatabaseModel.EncloseInIdentifiers(tableName)} FROM ({sqlText}) A";

    internal Func<DapperContext, string, string, string> GetOleDbDropTableIfExistsText { get; set; } = (database, schemaName, tableName) =>
        $"IF EXISTS (SELECT 1 FROM information_schema.tables where table_name='{tableName}' AND table_schema='{(string.IsNullOrEmpty(schemaName) ? "dbo" : schemaName)}') " +
        $"DROP TABLE {database.DatabaseModel.EncloseInIdentifiers(schemaName)}.{database.DatabaseModel.EncloseInIdentifiers(tableName)}";

    internal Func<DapperContext, string, string, string> GetOdbcDropTableIfExistsText { get; set; } =
        (database, schemaName, tableName) =>
            $"IF EXISTS (SELECT 1 FROM information_schema.tables where table_name='{tableName}' AND table_schema='{(string.IsNullOrEmpty(schemaName) ? "dbo" : schemaName)}') " +
            $"DROP TABLE {database.DatabaseModel.EncloseInIdentifiers(schemaName)}.{database.DatabaseModel.EncloseInIdentifiers(
                tableName)}";

    internal Func<DapperContext, string, string, string> GetSqlClientDropTableIfExistsText { get; set; } =
        (database, schemaName, tableName) =>
        {
            schemaName = string.IsNullOrEmpty(schemaName) ? "dbo" : schemaName;
            return
                $"IF EXISTS (SELECT 1 FROM information_schema.tables where table_name='{tableName}' AND table_schema='{schemaName}') " +
                $"DROP TABLE {database.DatabaseModel.EncloseInIdentifiers(schemaName)}.{database.DatabaseModel.EncloseInIdentifiers(
                    tableName)}";
        };

    internal Func<IDapperContext, string, string, string> GetOleDbCreateTableAsSelectText { get; set; } =
        (database, tableName, sqlText) =>
            $"SELECT * into {database.DatabaseModel.EncloseInIdentifiers(tableName)} FROM ({sqlText}) A";

    internal Func<IDapperContext, string, string, string> GetOdbcCreateTableAsSelectText { get; set; } =
        (database, tableName, sqlText) =>
            $"SELECT * into {database.DatabaseModel.EncloseInIdentifiers(tableName)} FROM ({sqlText}) A";

    public void AddStandardFactories()
    {
        DataAccessProviderFactories.Factories.Add(SqlClient, SqlClientFactory.Instance);
        DataAccessProviderFactories.Factories.Add(OleDb, OleDbFactory.Instance);
        DataAccessProviderFactories.Factories.Add(Odbc, OdbcFactory.Instance);
    }

    public bool AttachStandardEvents(DbDataAdapter dbDataAdapter, DapperContext dataBaseDataAccess,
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

    public bool GetStandardDataAdapter(DbDataAdapter returnVal, Delegate lowLevelGetterRowUpdated)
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

    public bool StandardBigInt(out Enum? longType, IDapperContext context)
    {
        switch (((DapperContext)context).Factory.ProviderTypeNamespace)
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

        longType = null;
        return false;
    }

    public bool StandardBinary(out Enum? variantType, IDapperContext context)
    {
        switch (((DapperContext)context).Factory.ProviderTypeNamespace)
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

        variantType = null;
        return false;
    }

    public bool StandardBoolType(out Enum? boolType, IDapperContext context)
    {
        switch (((DapperContext)context).Factory.ProviderTypeNamespace)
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

        boolType = null;
        return false;
    }

    public bool StandardCastValueToCorrectDatabaseType(int value, out Enum? @enum,
        IDapperContext context)
    {
        switch (((DapperContext)context).Factory.ProviderTypeNamespace)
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

        @enum = null;
        return false;
    }

    public bool StandardChar(out Enum? fixedStringType, IDapperContext context)
    {
        switch (((DapperContext)context).Factory.ProviderTypeNamespace)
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

        fixedStringType = null;
        return false;
    }

    public bool StandardDatabaseTypes(string providerName, out Type? type)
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

    public bool StandardDateTime(out Enum? dateType, IDapperContext context)
    {
        switch (((DapperContext)context).Factory.ProviderTypeNamespace)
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

        dateType = null;
        return false;
    }

    public bool StandardDecimal(out Enum? decimalType, IDapperContext context)
    {
        switch (((DapperContext)context).Factory.ProviderTypeNamespace)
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

        decimalType = null;
        return false;
    }

    public bool StandardDouble(out Enum? doubleType, IDapperContext context)
    {
        switch (((DapperContext)context).Factory.ProviderTypeNamespace)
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

        doubleType = null;
        return false;
    }

    public bool StandardInteger(out Enum? intType, IDapperContext context)
    {
        switch (((DapperContext)context).Factory.ProviderTypeNamespace)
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

        intType = null;
        return false;
    }

    public bool StandardSingle(out Enum? singleType, IDapperContext context)
    {
        switch (((DapperContext)context).Factory.ProviderTypeNamespace)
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

        singleType = null;
        return false;
    }

    public bool StandardSmallInt(out Enum? smallIntType, IDapperContext context)
    {
        switch (((DapperContext)context).Factory.ProviderTypeNamespace)
        {
            case Odbc:
                {
                    smallIntType = OdbcType.SmallInt;
                    return true;
                }

            case OleDb:
                {
                    smallIntType = OleDbType.SmallInt;
                    return true;
                }

            case SqlClient:
                {
                    smallIntType = SqlDbType.SmallInt;
                    return true;
                }
        }

        smallIntType = null;
        return false;
    }

    public bool StandardTinyInt(out Enum? tinyIntType, IDapperContext context)
    {
        switch (((DapperContext)context).Factory.ProviderTypeNamespace)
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

        tinyIntType = null;
        return false;
    }

    public bool StandardVarChar(out Enum? stringType, IDapperContext context)
    {
        switch (((DapperContext)context).Factory.ProviderTypeNamespace)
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

        stringType = null;
        return false;
    }

    public bool StandardDateTimeOffset(out string? dateTimeOffsetType,
        IDapperContext context)
    {
        switch (((DapperContext)context).Factory.ProviderTypeNamespace)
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

        dateTimeOffsetType = null;
        return false;
    }

    public bool StandardByte(out Enum? byteType, IDapperContext context)
    {
        switch (((DapperContext)context).Factory.ProviderTypeNamespace)
        {
            case Odbc:
                {
                    byteType = OdbcType.TinyInt;
                    return true;
                }

            case OleDb:
                {
                    byteType = OleDbType.UnsignedTinyInt;
                    return true;
                }

            case SqlClient:
                {
                    byteType = SqlDbType.TinyInt;
                    return true;
                }
        }

        byteType = null;
        return false;
    }

    public bool StandardUInt16(out Enum? uInt16Type, IDapperContext context)
    {
        switch (((DapperContext)context).Factory.ProviderTypeNamespace)
        {
            case Odbc:
                {
                    uInt16Type = OdbcType.SmallInt;
                    return true;
                }

            case OleDb:
                {
                    uInt16Type = OleDbType.UnsignedSmallInt;
                    return true;
                }

            case SqlClient:
                {
                    uInt16Type = SqlDbType.SmallInt;
                    return true;
                }
        }

        uInt16Type = null;
        return false;
    }

    public bool StandardUInt32(out Enum? uInt32Type, IDapperContext context)
    {
        switch (((DapperContext)context).Factory.ProviderTypeNamespace)
        {
            case Odbc:
                {
                    uInt32Type = OdbcType.Int;
                    return true;
                }

            case OleDb:
                {
                    uInt32Type = OleDbType.UnsignedInt;
                    return true;
                }

            case SqlClient:
                {
                    uInt32Type = SqlDbType.Int;
                    return true;
                }
        }

        uInt32Type = null;
        return false;
    }

    public bool StandardUInt64(out Enum? uInt64Type, IDapperContext context)
    {
        switch (((DapperContext)context).Factory.ProviderTypeNamespace)
        {
            case Odbc:
                {
                    uInt64Type = OdbcType.BigInt;
                    return true;
                }

            case OleDb:
                {
                    uInt64Type = OleDbType.UnsignedBigInt;
                    return true;
                }

            case SqlClient:
                {
                    uInt64Type = SqlDbType.BigInt;
                    return true;
                }
        }

        uInt64Type = null;
        return false;
    }

    public bool StandardSByte(out Enum? sByteType, IDapperContext context)
    {
        switch (((DapperContext)context).Factory.ProviderTypeNamespace)
        {
            case Odbc:
                {
                    sByteType = OdbcType.SmallInt;
                    return true;
                }

            case OleDb:
                {
                    sByteType = OleDbType.TinyInt;
                    return true;
                }

            case SqlClient:
                {
                    sByteType = SqlDbType.SmallInt;
                    return true;
                }
        }

        sByteType = null;
        return false;
    }

    public bool StandardGuid(out Enum? guidType, IDapperContext context)
    {
        switch (((DapperContext)context).Factory.ProviderTypeNamespace)
        {
            case Odbc:
                {
                    guidType = OdbcType.VarChar;
                    return true;
                }

            case OleDb:
                {
                    guidType = OleDbType.Guid;
                    return true;
                }

            case SqlClient:
                {
                    guidType = SqlDbType.UniqueIdentifier;
                    return true;
                }
        }

        guidType = null;
        return false;
    }

    public Func<IDapperContext, string, string, string> GetCreateTableAsSelectText(string providerNamespace)
    {
        if (providerNamespace == SqlClient)
        {
            return GetSqlClientCreateTableAsSelectText;
        }

        if (providerNamespace == OleDb)
        {
            return GetOleDbCreateTableAsSelectText;
        }

        if (providerNamespace == Odbc)
        {
            return GetOdbcCreateTableAsSelectText;
        }

        // Default: use provider-specific CreateTableAsSelect on the context's factory if available
        return (db, table, sql) => ((DapperContext)db).Factory.CreateTableAsSelect?.Invoke(table, sql) ?? string.Empty;
    }

    public string GetCreateTableAsSelectText(IDapperContext database, string tableName, string sqlText)
    {
        var providerNamespace = ((DapperContext)database).Factory.ProviderTypeNamespace;
        var func = GetCreateTableAsSelectText(providerNamespace);
        return func(database, tableName, sqlText) ?? string.Empty;
    }

    public Func<DapperContext, string, string, string> GetDropTableIfExistsText(string providerNamespace)
    {
        if (providerNamespace == SqlClient)
        {
            return GetSqlClientDropTableIfExistsText;
        }

        if (providerNamespace == OleDb)
        {
            return GetOleDbDropTableIfExistsText;
        }

        if (providerNamespace == Odbc)
        {
            return GetOdbcDropTableIfExistsText;
        }

        return (db, schema, table) => string.Empty;
    }

    public string GetDropTableIfExistsText(DapperContext database, string schemaName, string tableName)
    {
        var providerNamespace = database.Factory.ProviderTypeNamespace;
        var func = GetDropTableIfExistsText(providerNamespace);
        return func(database, schemaName, tableName) ?? string.Empty;
    }
}