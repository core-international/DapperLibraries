using System.Data;

namespace DapperLibrary.Interfaces;

public interface IPrimaryKeysForTableType
{
    public string SetPrimaryKeysForTableType(DataTable table);
}