#if NET461
extern alias ms;
using Common_DbParameter = ms::System.Data.Common.DbParameter;
#else
using Common_DbParameter = System.Data.Common.DbParameter;
#endif
using System;
using DapperLibrary.Data.Helpers;
using DapperLibrary.Data.Wrappers.Base;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces.Data;

namespace DapperLibrary.Data.ToSelectUtility;

public class ToSelectUtilityBase : IToSelectUtility
{
    private readonly WrapperBase _wrapper;

    protected ToSelectUtilityBase(WrapperBase wrapperBase)
    {
        _wrapper = wrapperBase;
    }

    public string ToSelect(out object[]? values, params string[] columnNames)
    {
        return ToSelect(null, out values, false, false, true, columnNames);
    }

    public string ToSelect(bool selectIdentity, bool useIdentityInitializer,
        out object[]? values, params string[] columnNames)
    {
        return ToSelect(null, out values, selectIdentity, useIdentityInitializer, true, columnNames);
    }

    public string ToSelect(params string[] columnNames)
    {
        return ToSelect(false, false, columnNames);
    }

    public string ToSelect(bool selectIdentity, bool useIdentityInitializer, params string[] columnNames)
    {
        return ToSelect(null, out _, selectIdentity, useIdentityInitializer, false, columnNames);
    }

    public string ToSelect(IDapperContext? dataBase, bool selectIdentity, bool useIdentityInitializer,
        params string[] columnNames)
    {
        return ToSelect(dataBase, out _, selectIdentity, useIdentityInitializer,
            false, columnNames);
    }

    public string ToSelect(IDapperContext? database, params string[] columnNames)
    {
        return ToSelect(database, out _, false, false, false, columnNames);
    }

    public string ToSelect(IDapperContext? database, out object[]? values,
        params string[] columnNames)
    {
        return ToSelect(database, out values, false, false, true, columnNames);
    }

    public string ToSelect(IDapperContext? database, out object[]? values,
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

        var returnValue = DataTableToSelectHelper.FillWithData(_wrapper.DataTable, database, out values,
            selectIdentity, useIdentityInitializer, columnNames, noRows, useValues);

        return returnValue.Append(noRows ? " WHERE 0=1" : string.Empty).ToString();
    }

    public string? ToSelectAdding(string beforeStart, string beforeEnd,
        params string[] columnNames)
    {
        return ToSelectAdding(false, false, beforeStart, beforeEnd, columnNames);
    }

    public string? ToSelectAdding(bool selectIdentity,
        bool useIdentityInitializer, string beforeStart, string beforeEnd, params string[] columnNames)
    {
        var select = DataTableToSelectUtility.ToSelect(_wrapper.DataTable, selectIdentity, useIdentityInitializer,
            columnNames);

        return TableNameHelper.GetToSelectAdding(_wrapper.DataTable?.TableName??String.Empty, beforeStart, beforeEnd, select);
    }

    public string ToSelectWithParameters(out Common_DbParameter[] dbParameters,
        params string[] columnNames)
    {
        using var dataBase = DapperContext.CreateInstance();
        return ToSelectWithParameters(dataBase, false, false,
            out dbParameters, columnNames);
    }

    public string ToSelectWithParameters(bool selectIdentity,
        bool useIdentityInitializer, out Common_DbParameter[] dbParameters, params string[] columnNames)
    {
        using (var dataBase = DapperContext.CreateInstance())
        {
            return ToSelectWithParameters(dataBase, selectIdentity, useIdentityInitializer,
                out dbParameters, columnNames);
        }
    }

    public string ToSelectWithParameters(IDapperContext database,
        out Common_DbParameter[] dbParameters, params string[] columnNames)
    {
        var returnValue = ToSelect(false, false, out var values, columnNames);

        returnValue = new ParameterReplacerHelperInternal(database)
            .CreateParameters(returnValue, out dbParameters, values);
        return returnValue??string.Empty;
    }

    public string ToSelectWithParameters(IDapperContext database,
        bool selectIdentity, bool useIdentityInitializer, out Common_DbParameter[] dbParameters,
        params string[] columnNames)
    {
        var returnValue = ToSelect(selectIdentity, useIdentityInitializer, out var values, columnNames);

        returnValue = new ParameterReplacerHelperInternal(database)
            .CreateParameters(returnValue, out dbParameters, values);
        return returnValue??string.Empty;
    }
}