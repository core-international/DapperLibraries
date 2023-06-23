
using System.Data.Common;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Internals.Interfaces.Data;

internal interface IToSelectUtility
{
    string ToSelect(out object[] values, params string[] columnNames);

    string ToSelect(bool selectIdentity, bool useIdentityInitializer,
        out object[] values, params string[] columnNames);

    string ToSelect(params string[] columnNames);

    string ToSelect(bool selectIdentity, bool useIdentityInitializer, params string[] columnNames);

    string ToSelect(DapperContext database, params string[] columnNames);

    string ToSelect(DapperContext database, bool selectIdentity, bool useIdentityInitializer, params string[] columnNames);

    string ToSelect(DapperContext database, out object[] values,
        params string[] columnNames);

    string ToSelect(DapperContext database, out object[] values,
        bool selectIdentity, bool useIdentityInitializer, bool useValues, params string[] columnNames);

    string ToSelectAdding(string beforeStart, string beforeEnd,
        params string[] columnNames);

    string ToSelectAdding(bool selectIdentity,
        bool useIdentityInitializer, string beforeStart, string beforeEnd, params string[] columnNames);

    string ToSelectWithParameters(out DbParameter[] dbParameters,
        params string[] columnNames);

    string ToSelectWithParameters(bool selectIdentity,
        bool useIdentityInitializer, out DbParameter[] dbParameters, params string[] columnNames);

    string ToSelectWithParameters(DapperContext database,
        out DbParameter[] dbParameters, params string[] columnNames);

    string ToSelectWithParameters(DapperContext database,
        bool selectIdentity, bool useIdentityInitializer, out DbParameter[] dbParameters,
        params string[] columnNames);
}