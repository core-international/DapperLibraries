using System.Data;

namespace DapperLibrary.Model;

public class NameFieldNameVersion
{
    public NameFieldNameVersion(string name, string fieldName, DataRowVersion version)
    {
        Name = name;
        FieldName = fieldName;
        Version = version;
    }

    public string Name { get; set; }
    public string FieldName { get; set; }
    public DataRowVersion Version { get; set; }

}