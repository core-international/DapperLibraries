using System.Data;

namespace DapperLibrary.DbContexts.Data;

public class FieldProperties
{
    public FieldProperties(string name, string fieldName, DataRowVersion version)
    {
        Name = name;
        FieldName = fieldName;
        Version = version;
    }

    public string Name { get; set; }
    public string FieldName { get; set; }
    public DataRowVersion Version { get; set; }

}