using System.Data;
using DapperLibrary.Data;

namespace DapperLibrary.Extensions.Archive.Tests.Helpers;

/// <summary>
/// Declares a fixed set of columns as the primary key of whatever table the archiver hands it.
/// A real application resolves the keys from the entity type; the tests only need the keys to be
/// applied, and they also record which tables were asked about so a test can prove the hook ran.
/// </summary>
public sealed class PrimaryKeysForNamedColumns : IPrimaryKeysForTableType
{
    private readonly string[] _columnNames;

    public PrimaryKeysForNamedColumns(params string[] columnNames)
    {
        _columnNames = columnNames;
    }

    public List<string> TablesSeen { get; } = new();

    public string SetPrimaryKeysForTableType(DataTable? table)
    {
        if (table == null)
        {
            return string.Empty;
        }

        TablesSeen.Add(table.TableName);
        table.PrimaryKey = _columnNames
            .Select(columnName => table.Columns[columnName])
            .Where(column => column != null)
            .ToArray()!;
        return table.TableName;
    }
}
