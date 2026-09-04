#if NET461
extern alias ms;
using DbType = ms::System.Data.DbType;
using SqlDbType = ms::System.Data.SqlDbType;
#else
using DbType = System.Data.DbType;
using SqlDbType = System.Data.SqlDbType;
#endif
using System;
using System.Runtime.InteropServices;

namespace DapperLibrary.Model;

[StructLayout(LayoutKind.Sequential)]
internal class DbTypeMapEntry
{
    public DbType DbType;

    public SqlDbType SqlDbType;

    public Type Type;

    public DbTypeMapEntry(Type type, DbType dbType, SqlDbType sqlDbType)
    {
        Type = type;
        DbType = dbType;
        SqlDbType = sqlDbType;
    }
}