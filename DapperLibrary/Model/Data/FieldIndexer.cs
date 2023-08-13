namespace DapperLibrary.Data;

public class FieldIndexer
{
    private readonly DataTableWithPositioning _parent;

    public FieldIndexer(DataTableWithPositioning parent)
    {
        _parent = parent;
    }

    public int Count => _parent.Columns.Count;

    public object this[string fieldName]
    {
        get => _parent.Rows[_parent.Position][fieldName];
        set => _parent.Rows[_parent.Position][fieldName] = value;
    }

    public object this[int index]
    {
        get => _parent.Rows[_parent.Position][index];
        set => _parent.Rows[_parent.Position][index] = value;
    }
}