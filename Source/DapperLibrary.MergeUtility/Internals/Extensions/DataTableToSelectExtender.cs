#if NET461
extern alias ms;
using DataTable = ms::System.Data.DataTable;
#else
using DataTable = System.Data.DataTable;
#endif
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions;

internal static class DataTableToSelectExtender
{
    extension(DataTable? dataTable)
    {
        public (string Statement, object[]? Values) ToSelect(bool selectIdentity, bool useIdentityInitializer,
            params string[] columnNames)
        {
            return dataTable.GetToSelectUtility().ToSelect(null, 
                selectIdentity,
                useIdentityInitializer, true, columnNames);
        }

        public (string Statement, object[]? Values) ToSelect(params string[] columnNames)
        {
            return dataTable.GetToSelectUtility().ToSelect(false, false, 
                columnNames);
        }
    }

    extension(IDapperContext database)
    {
        public (string Statement, object[]? Values) ToSelect(DataTable? dataTable, params string[] columnNames)
        {
            return dataTable.GetToSelectUtility().ToSelect(database, 
                false, false, false, columnNames);
        }

        public (string Statement, object[]? Values) ToSelect(DataTable? dataTable, bool selectIdentity,
            bool useIdentityInitializer, params string[] columnNames)
        {
            return dataTable.GetToSelectUtility().ToSelect(database, selectIdentity,
                useIdentityInitializer, false, columnNames);
        }

        public (string Statement, object[]? Values) ToSelect(DataTable? dataTable, bool useValues, params string[] columnNames)
        {
            return dataTable.GetToSelectUtility().ToSelect(database, 
                false, false, useValues,
                columnNames);
        }

        public (string Statement, object[]? Values) ToSelect(DataTable? dataTable, 
            bool selectIdentity, bool useIdentityInitializer, bool useValues, params string[] columnNames)
        {
            return dataTable.GetToSelectUtility().ToSelect(database, 
                selectIdentity,
                useIdentityInitializer, useValues, columnNames);
        }
    }
}