using DapperLibrary;

namespace System.Data
{
    public static class DataColumnExtension
    {
        extension(DataColumn column)
        {
            public string GetTypeFor(string mappedColumnType, string textType)
            {
                return DataColumnExtensionInternal.GetTypeFor(column, mappedColumnType, textType);
            }
        }
    }
}
