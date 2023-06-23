using System;
using System.Data;
using System.Runtime.InteropServices;

namespace DapperLibrary.Internals.Model;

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