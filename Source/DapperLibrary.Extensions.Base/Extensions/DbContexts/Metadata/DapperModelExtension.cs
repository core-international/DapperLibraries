using System;
using System.Data;
using DapperLibrary.DbContexts.Model;

namespace DapperLibrary.DbContexts;

public static class DapperModelExtension
{
    extension(IDapperContext context)
    {
        public string RemoveIdentifiers(string? value)
        {
            return context.DatabaseModel.RemoveIdentifiers(value);
        }

        public string MakeList(DataColumn[] columns, int maxColumnLength,
            Func<string, int, string>? makeSafe = null)
        {
            return context.DatabaseModel.MakeList(columns, maxColumnLength, makeSafe);
        }

        public string MakeList(DataColumnCollection columns, Func<string, string> mappedColumnType,
            int maxColumnLength, string textType, Func<DataColumn, string>? getTypeFor = null,
            Func<string, int, string>? makeSafe = null)
        {
            return context.DatabaseModel.MakeList(columns, mappedColumnType, maxColumnLength, textType, 
                out _, getTypeFor, makeSafe);
        }

        public string MakeList(DataColumnCollection columns, Func<string, string> mappedColumnType,
            int maxColumnLength, string textType, out string[] columnDefinitions,
            Func<DataColumn, string>? getTypeFor = null,
            Func<string, int, string>? makeSafe = null)
        {
            return context.DatabaseModel.MakeList(columns, mappedColumnType, maxColumnLength, textType, 
                out columnDefinitions, getTypeFor, makeSafe);
        }

        public string GetCreateTableSql(DataTable? table, int primaryKeySize)
        {
            return context.DatabaseModel.GetCreateTableSql(table, primaryKeySize);
        }

        public void DumpRowsInState(DataTable? dataTable, DataRowState dataRowState)
        {
            context.DatabaseModel.DumpRowsInState(dataTable, dataRowState);
        }

        public string EncloseInIdentifiers(string? name)
        {
            return context.DatabaseModel.EncloseInIdentifiers(name);
        }

        public string MakeSafe(string? inputValue, int maxColumnLength, bool firstLetterUppercase)
        {
            return context.DatabaseModel.MakeSafe(inputValue, maxColumnLength, firstLetterUppercase);
        }
    }
}