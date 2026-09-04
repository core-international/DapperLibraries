using System.Data;

namespace DapperLibrary.Data;

public interface IPrimaryKeysForTableType
{
    public string SetPrimaryKeysForTableType(DataTable? table);
}