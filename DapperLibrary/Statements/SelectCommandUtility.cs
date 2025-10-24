using System.Linq;
using DapperLibrary.Data.Manipulation;
using DapperLibrary.DbContexts;
using DapperLibrary.Model;

namespace DapperLibrary.Statements;

public static class SelectCommandUtility
{
    public static string ToSelect(IDatabaseModel databaseModel ,string tableName, string where, object?[] objects, params string[]? columns)
    {
        if (string.IsNullOrEmpty(where))
        {
            where = "1=1";
        }

        var join = "*";
        if (columns is { Length: > 0 })
        {
            join = string.Join(", ", columns.Select(c => databaseModel.EncloseInIdentifiers(c)).ToArray());
        }

        return $"select {join} from {databaseModel.EncloseInIdentifiers(tableName)} where {where}";
    }

    public static string ToSelectCommandText(DatabaseModel databaseModel,string tableName, params string[] columns)
    {
        return
            $"select {string.Join(", ", columns.Select(c => databaseModel.EncloseInIdentifiers(c)).ToArray())} from {databaseModel.EncloseInIdentifiers(tableName)}";
    }
}