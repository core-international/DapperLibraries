#if NET461
extern alias ms;
using Common_DbParameter = ms::System.Data.Common.DbParameter;
#else
using Common_DbParameter = System.Data.Common.DbParameter;
#endif
using DapperLibrary.Data.Wrappers.Base;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions;
using DapperLibrary.Factory;
using DapperLibrary.Interfaces.Data;

namespace DapperLibrary.Data.ToSelectUtility;

public class ToSelectUtility : IToSelectUtility
{
    private readonly WrapperBase _wrapper;

    protected internal ToSelectUtility(WrapperBase wrapperBase)
    {
        _wrapper = wrapperBase;
    }

    public (string Statement, object[]? Values) ToSelect(params string[] columnNames)
    {
        return ToSelect(null, false, false, 
            true, columnNames);
    }

    public (string Statement, object[]? Values) ToSelect(bool selectIdentity, bool useIdentityInitializer, params string[] columnNames)
    {
        return ToSelect(null, selectIdentity, useIdentityInitializer, false, 
            columnNames);
    }

    public (string Statement, object[]? Values) ToSelect(bool selectIdentity, bool useIdentityInitializer, bool useValues, params string[] columnNames)
    {
        return ToSelect(null, selectIdentity, useIdentityInitializer, useValues, columnNames);
    }

    public (string Statement, object[]? Values) ToSelect(IDapperContext? dataBase, bool selectIdentity, bool useIdentityInitializer,
        params string[] columnNames)
    {
        return ToSelect(dataBase, selectIdentity, useIdentityInitializer,
            false, columnNames);
    }

    public (string Statement, object[]? Values) ToSelect(IDapperContext? database, params string[] columnNames)
    {
        return ToSelect(database, false, false, true,
            columnNames);
    }

    public (string Statement, object[]? Values) ToSelect(IDapperContext? database, 
        bool selectIdentity, bool useIdentityInitializer, bool useValues, params string[] columnNames)
    {
        var noRows = (_wrapper.DataTable?.Rows.Count??0) == 0;
        if (noRows)
        {
            if (useIdentityInitializer)
            {
                selectIdentity = true;
            }

            _wrapper.DataTable?.Rows.Add(_wrapper.DataTable.NewRow());
        }

        var (returnValue, values) = database.FillWithData(_wrapper.DataTable, selectIdentity, useIdentityInitializer, columnNames, noRows, useValues);

        return (returnValue.Append(noRows ? " WHERE 0=1" : string.Empty).ToString(), values);
    }

    public (string Statement, Common_DbParameter[] dbParameters) ToSelectAdding(string beforeStart, string beforeEnd,
        params string[] columnNames)
    {
        return ToSelectAdding(false, false, beforeStart, beforeEnd, columnNames);
    }

    public (string Statement, Common_DbParameter[] dbParameters) ToSelectAdding(bool selectIdentity, bool useIdentityInitializer, string beforeStart, 
        string beforeEnd, params string[] columnNames)
    {
        var selectAdding = _wrapper.DataTable.ToSelectAdding(selectIdentity, useIdentityInitializer, beforeStart, beforeEnd, columnNames);
        return (selectAdding??string.Empty, new Common_DbParameter[0]);
    }

    public (string Statement, Common_DbParameter[] dbParameters) ToSelectWithParameters(
        params string[] columnNames)
    {
        using var dataBase = DapperContextFactory.Instance.CreateDapperContext();
#pragma warning disable CS8604
        return ToSelectWithParameters(dataBase, false, false,
            columnNames);
#pragma warning restore CS8604
    }

    public (string Statement, Common_DbParameter[] dbParameters) ToSelectWithParameters(bool selectIdentity,
        bool useIdentityInitializer, params string[] columnNames)
    {
        using var dataBase = DapperContextFactory.Instance.CreateDapperContext();
#pragma warning disable CS8604
        return ToSelectWithParameters(dataBase, selectIdentity, useIdentityInitializer,
            columnNames);
#pragma warning restore CS8604
    }

    public (string Statement, Common_DbParameter[] dbParameters) ToSelectWithParameters(IDapperContext database,
        params string[] columnNames)
    {
        var (returnValue, values) = ToSelect(database, false, false, true, 
            columnNames);

        returnValue = database
            .CreateParameters(returnValue, out var dbParameters, values);
        return (returnValue??string.Empty, dbParameters);
    }

    public (string Statement, Common_DbParameter[] dbParameters) ToSelectWithParameters(IDapperContext database,
        bool selectIdentity, bool useIdentityInitializer, 
        params string[] columnNames)
    {
        var (returnValue, values) = ToSelect(selectIdentity, useIdentityInitializer, true, 
            columnNames);

        returnValue = database
            .CreateParameters(returnValue, out var dbParameters, values);
        return (returnValue??string.Empty, dbParameters);
    }
}