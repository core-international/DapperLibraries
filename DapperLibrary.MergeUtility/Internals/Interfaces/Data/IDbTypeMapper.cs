using System;
using System.Data;
using DapperLibrary.Internals.Model;

namespace DapperLibrary.Internals.Interfaces.Data;

internal interface IDbTypeMapper
{
    DbTypeMapEntry Find(DbType dbType);

    DbTypeMapEntry Find(SqlDbType sqlDbType);

    DbTypeMapEntry Find(Type type);

    DbType ToDbType(SqlDbType sqlDbType);

    DbType ToDbType(Type type);

    Type ToNetType(DbType dbType, out string dateTimeOffsetType);

    Type ToNetType(SqlDbType sqlDbType);

    SqlDbType ToSqlDbType(DbType dbType);

    SqlDbType ToSqlDbType(Type type);
}