#if NET461
extern alias ms;

using DbType = ms::System.Data.DbType;
using SqlDbType = ms::System.Data.SqlDbType;
#else
using System.Data;
#endif

using System;
using DapperLibrary.Model;

namespace DapperLibrary.Interfaces.Data;

internal interface IDbTypeMapper
{
    DbTypeMapEntry? Find(DbType dbType);

    DbTypeMapEntry? Find(SqlDbType sqlDbType);

    DbTypeMapEntry? Find(Type type);

    DbType ToDbType(SqlDbType sqlDbType);

    DbType ToDbType(Type type);

    Type ToNetType(DbType dbType, out string dateTimeOffsetType);

    Type ToNetType(SqlDbType sqlDbType);

    SqlDbType ToSqlDbType(DbType dbType);

    SqlDbType ToSqlDbType(Type type);
}