using System.Linq;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.Model;

namespace DapperLibrary.DbContexts;

internal static class SelectCommandUtilityInternal
{
    extension(IDatabaseModel databaseModel)
    {
        public string ToSelect(string tableName, string where, object?[] objects, params string[]? columns)
        {
            if (string.IsNullOrEmpty(where))
            {
                where = "1=1";
            }

            var join = "*";
            if (columns is { Length: > 0 })
            {
                join = string.Join(", ", columns.Select(databaseModel.EncloseInIdentifiers).ToArray());
            }

            return $"select {join} from {databaseModel.EncloseInIdentifiers(tableName)} where {where}";
        }

        public string ToSelectCommandText(string tableName, params string[] columns)
        {
            var encloseInIdentifiers = databaseModel.EncloseInIdentifiers(tableName);
            return
                $"select {string.Join(", ", columns.Select(databaseModel.EncloseInIdentifiers).ToArray())} from {encloseInIdentifiers}";
        }
    }
}