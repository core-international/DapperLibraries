using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using DapperLibrary.Attributes;

namespace DapperLibrary.Data.Manipulation;

internal static class ColumnsToPropertyAssociations
{
    public static Dictionary<string, string> Get<T>()
    {
        var dictionary = new Dictionary<string, string>();
        var properties = typeof(T).GetProperties(BindingFlags.Public | 
                                                 BindingFlags.Instance);
        foreach (var propertyInfo in properties)
        {
            var propertyName = propertyInfo.Name;
            var firstOrDefault = (ColumnNameAttribute?)propertyInfo.GetCustomAttributes(
                typeof(ColumnNameAttribute),
                true)?.FirstOrDefault();
            var name = firstOrDefault?.Name;
            dictionary.Add(!string.IsNullOrEmpty(name)?name:propertyName, propertyName);
        }

        return dictionary;
    }
}