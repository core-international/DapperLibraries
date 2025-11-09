using DapperLibrary.Model;

namespace DapperLibrary.DbContexts;

public static class SelectCommandUtility
{
    extension(IDatabaseModel databaseModel)
    {
        public string ToSelect(string tableName, string where, object?[] objects, params string[]? columns)
        {
            return SelectCommandUtilityInternal.ToSelect(databaseModel, tableName, where, objects, columns);
        }

        public string ToSelectCommandText(string tableName, params string[] columns)
        {
            return SelectCommandUtilityInternal.ToSelectCommandText(databaseModel, tableName, columns);
        }
    }
}