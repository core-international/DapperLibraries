#if NET461
extern alias ms;
using DbType = ms::System.Data.DbType;
using SqlDbType = ms::System.Data.SqlDbType;
#else
using DbType = System.Data.DbType;
using SqlDbType = System.Data.SqlDbType;
#endif
using System;
using System.Collections.Generic;
using DapperLibrary.Interfaces.Data;
using DapperLibrary.Model;

namespace DapperLibrary.Data.Mapping;

internal class DbTypeMapperInternal : IDbTypeMapper
{
    private readonly List<DbTypeMapEntry> _dbTypeList = new();

    internal DbTypeMapperInternal()
    {
        var entry = new DbTypeMapEntry(typeof(bool), DbType.Boolean, SqlDbType.Bit);
        _dbTypeList.Add(entry);
        entry = new DbTypeMapEntry(typeof(char), DbType.AnsiString, SqlDbType.VarChar);
        _dbTypeList.Add(entry);
        entry = new DbTypeMapEntry(typeof(byte), DbType.Byte, SqlDbType.TinyInt);
        _dbTypeList.Add(entry);
        entry = new DbTypeMapEntry(typeof(byte[]), DbType.Binary, SqlDbType.Image);
        _dbTypeList.Add(entry);
        entry = new DbTypeMapEntry(typeof(DateTime), DbType.DateTime, SqlDbType.DateTime);
        _dbTypeList.Add(entry);
        entry = new DbTypeMapEntry(typeof(decimal), DbType.Decimal, SqlDbType.Decimal);
        _dbTypeList.Add(entry);
        entry = new DbTypeMapEntry(typeof(TimeSpan), DbType.Time, SqlDbType.Time);
        _dbTypeList.Add(entry);
        entry = new DbTypeMapEntry(typeof(DateTimeOffset), DbType.DateTimeOffset, SqlDbType.DateTimeOffset);
        _dbTypeList.Add(entry);
        entry = new DbTypeMapEntry(typeof(float), DbType.Single, SqlDbType.Real);
        _dbTypeList.Add(entry);
        entry = new DbTypeMapEntry(typeof(double), DbType.Double, SqlDbType.Float);
        _dbTypeList.Add(entry);
        entry = new DbTypeMapEntry(typeof(Guid), DbType.Guid, SqlDbType.UniqueIdentifier);
        _dbTypeList.Add(entry);
        entry = new DbTypeMapEntry(typeof(short), DbType.Int16, SqlDbType.SmallInt);
        _dbTypeList.Add(entry);
        entry = new DbTypeMapEntry(typeof(int), DbType.Int32, SqlDbType.Int);
        _dbTypeList.Add(entry);
        entry = new DbTypeMapEntry(typeof(long), DbType.Int64, SqlDbType.BigInt);
        _dbTypeList.Add(entry);
        entry = new DbTypeMapEntry(typeof(object), DbType.Object, SqlDbType.Variant);
        _dbTypeList.Add(entry);
        entry = new DbTypeMapEntry(typeof(string), DbType.AnsiString, SqlDbType.VarChar);
        _dbTypeList.Add(entry);
    }

    public static IDbTypeMapper Instance { get; } = new DbTypeMapperInternal();

    public DbTypeMapEntry? Find(DbType dbType)
    {
        return Find(dbType, false);
    }

    public DbTypeMapEntry? Find(SqlDbType sqlDbType)
    {
        return Find(sqlDbType, false);
    }

    public DbTypeMapEntry? Find(Type type)
    {
        return Find(type, false);
    }

    public DbType ToDbType(SqlDbType sqlDbType)
    {
        return Find(sqlDbType, true)!.DbType;
    }

    public DbType ToDbType(Type type)
    {
        return Find(type, true)!.DbType;
    }

    public Type ToNetType(DbType dbType, out string dateTimeOffsetType)
    {
        dateTimeOffsetType = string.Empty;
        return Find(dbType, true)!.Type;
    }

    public Type ToNetType(SqlDbType sqlDbType)
    {
        return Find(sqlDbType, true)!.Type;
    }

    public SqlDbType ToSqlDbType(DbType dbType)
    {
        return Find(dbType, true)!.SqlDbType;
    }

    public SqlDbType ToSqlDbType(Type type)
    {
        return Find(type, true)!.SqlDbType;
    }

    private DbTypeMapEntry? Find(DbType dbType, bool throwExceptionIfNotFound)
    {
        object? obj2 = null;
        foreach (var entry in _dbTypeList)
        {
            if (entry.DbType == dbType)
            {
                obj2 = entry;
                break;
            }
        }

        if (throwExceptionIfNotFound && obj2 == null)
        {
            throw new ApplicationException("Referenced an unsupported DbType");
        }

        return (DbTypeMapEntry?)obj2;
    }

    private DbTypeMapEntry? Find(SqlDbType sqlDbType, bool throwExceptionIfNotFound)
    {
        object? obj2 = null;
        foreach (var entry in _dbTypeList)
        {
            if (entry.SqlDbType == sqlDbType)
            {
                obj2 = entry;
            }
        }

        if (throwExceptionIfNotFound && obj2 == null)
        {
            throw new ApplicationException(
                "Referenced an unsupported SqlDbType");
        }

        return (DbTypeMapEntry?)obj2;
    }

    private DbTypeMapEntry? Find(Type type, bool throwExceptionIfNotFound)
    {
        if (type.IsSubclassOf(typeof(Enum)))
        {
            type = typeof(int);
        }

        object? value = null;
        foreach (var entry in _dbTypeList)
        {
            if (entry.Type == type)
            {
                value = entry;
                break;
            }
        }

        if (throwExceptionIfNotFound && value == null)
        {
            throw new ApplicationException("Referenced an unsupported Type");
        }

        return (DbTypeMapEntry?)value;
    }
}