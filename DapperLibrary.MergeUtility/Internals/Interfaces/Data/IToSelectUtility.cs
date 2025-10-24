#if NET461
extern alias ms;
using Common_DbParameter = ms::System.Data.Common.DbParameter;
#else
using Common_DbParameter = System.Data.Common.DbParameter;
#endif
using DapperLibrary.DbContexts;

namespace DapperLibrary.Interfaces.Data;

internal interface IToSelectUtility
{
    string ToSelect(out object[]? values, params string[] columnNames);

    string ToSelect(bool selectIdentity, bool useIdentityInitializer,
        out object[]? values, params string[] columnNames);

    string ToSelect(params string[] columnNames);

    string ToSelect(bool selectIdentity, bool useIdentityInitializer, params string[] columnNames);

    string ToSelect(IDapperContext database, params string[] columnNames);

    string ToSelect(IDapperContext database, bool selectIdentity, bool useIdentityInitializer, params string[] columnNames);

    string ToSelect(IDapperContext? database, out object[]? values,
        params string[] columnNames);

    string ToSelect(IDapperContext? database, out object[]? values,
        bool selectIdentity, bool useIdentityInitializer, bool useValues, params string[] columnNames);

    string? ToSelectAdding(string beforeStart, string beforeEnd,
        params string[] columnNames);

    string? ToSelectAdding(bool selectIdentity,
        bool useIdentityInitializer, string beforeStart, string beforeEnd, params string[] columnNames);

    string ToSelectWithParameters(out Common_DbParameter[] dbParameters,
        params string[] columnNames);

    string ToSelectWithParameters(bool selectIdentity,
        bool useIdentityInitializer, out Common_DbParameter[] dbParameters, params string[] columnNames);

    string ToSelectWithParameters(IDapperContext database,
        out Common_DbParameter[] dbParameters, params string[] columnNames);

    string ToSelectWithParameters(IDapperContext database,
        bool selectIdentity, bool useIdentityInitializer, out Common_DbParameter[] dbParameters,
        params string[] columnNames);
}