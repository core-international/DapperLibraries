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
    (string Statement, object[]? Values) ToSelect(params string[] columnNames);

    (string Statement, object[]? Values) ToSelect(bool selectIdentity, bool useIdentityInitializer, params string[] columnNames);

    (string Statement, object[]? Values) ToSelect(IDapperContext database, params string[] columnNames);

    (string Statement, object[]? Values) ToSelect(IDapperContext database, bool selectIdentity, bool useIdentityInitializer, params string[] columnNames);

    (string Statement, object[]? Values) ToSelect(IDapperContext? database, 
        bool selectIdentity, bool useIdentityInitializer, bool useValues, params string[] columnNames);

    (string Statement, Common_DbParameter[] dbParameters) ToSelectAdding(string beforeStart, string beforeEnd,
        params string[] columnNames);

    (string Statement, Common_DbParameter[] dbParameters) ToSelectAdding(bool selectIdentity,
        bool useIdentityInitializer, string beforeStart, string beforeEnd, params string[] columnNames);

    (string Statement, Common_DbParameter[] dbParameters) ToSelectWithParameters(params string[] columnNames);

    (string Statement, Common_DbParameter[] dbParameters) ToSelectWithParameters(bool selectIdentity, bool useIdentityInitializer,  params string[] columnNames);

    (string Statement, Common_DbParameter[] dbParameters) ToSelectWithParameters(IDapperContext database,
        params string[] columnNames);

    (string Statement, Common_DbParameter[] dbParameters) ToSelectWithParameters(IDapperContext database,
        bool selectIdentity, bool useIdentityInitializer, 
        params string[] columnNames);
}