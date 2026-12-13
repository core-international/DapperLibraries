using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Linq;
using DapperLibrary.Data.Manipulation;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.Factory;

namespace DapperLibrary.Data;

public partial class DataTableWithPositioning : IDataTable
{
    private readonly IDapperContext? _database;

    [NonSerialized] private TablePosition? _positionHelper;

    public DataTable Table { get; }

    internal DataTableWithPositioning(IDapperContext? database, DataTable table)
    {
        _database = database;
        Table = table;
        Table.RowChanged += OnRowChanged;
        Table.RowChanging += OnRowChanging;
        Table.RowDeleted += OnRowDeleted;
        Table.RowDeleting += OnRowDeleting;
        Table.TableNewRow += OnTableNewRow;
        AttachEventHandlers();
    }

    public static implicit operator DataTable(DataTableWithPositioning source)
    {
        return source.Table;
    }

    private static DataTableWithPositioning? OpImplicit(DataTable? source)
    {
        return source == null ? null : new DataTableWithPositioning(DapperContextFactory.Instance.CreateDapperContext(), source);
    }

    public int AllowOverBy
    {
        get => TablePosition.GetAllowOverBy();
        set => TablePosition.SetAllowOverBy(Table, value);
    }

    public bool Bof => TablePosition.Bof(Table);

    public int Bookmark { get; set; }

    public IDapperContext? Database => _database;

    public bool Eof => TablePosition.Eof(Table);

    public FieldIndexer Fields
    {
        get { return field ??= new FieldIndexer(this); }
    }

    public object this[string fieldName]
    {
        get
        {
            if (_database?.ConvertNamesToUpperCase ?? false)
            {
                fieldName = fieldName.ToUpper();
                for (var i = 0; i < Columns.Count; i++)
                {
                    if (Table.Columns[i].ColumnName.ToUpper() == fieldName)
                    {
                        return Rows[Position][i];
                    }
                }

                throw new DapperContextException("Colunn does not exists!");
            }

            return Table.Rows[Position][fieldName];
        }
        set
        {
            if (_database?.ConvertNamesToUpperCase ?? false)
            {
                fieldName = fieldName.ToUpper();
                for (var i = 0; i < Columns.Count; i++)
                {
                    if (Columns[i].ColumnName.ToUpper() == fieldName)
                    {
                        Rows[Position][i] = value;
                        return;
                    }
                }

                throw new DapperContextException("Colunn does not exists!");
            }

            Rows[Position][fieldName] = value;
        }
    }

    public object this[int index]
    {
        get => Rows[Position][index];
        set => Rows[Position][index] = value;
    }

    public object this[int rowIndex, int colIndex]
    {
        get => Rows[rowIndex][colIndex];
        set => Rows[rowIndex][colIndex] = value;
    }

    public object this[int rowIndex, string columnName]
    {
        get
        {
            if (_database?.ConvertNamesToUpperCase ?? false)
            {
                columnName = columnName.ToUpper();
                for (var i = 0; i < Columns.Count; i++)
                {
                    if (Columns[i].ColumnName.ToUpper() == columnName)
                    {
                        return Rows[rowIndex][i];
                    }
                }

                throw new DapperContextException("Colunn does not exists!");
            }

            return Rows[rowIndex][columnName];
        }
        set
        {
            if (_database?.ConvertNamesToUpperCase ?? false)
            {
                columnName = columnName.ToUpper();
                for (var i = 0; i < Columns.Count; i++)
                {
                    if (Columns[i].ColumnName.ToUpper() == columnName)
                    {
                        Rows[rowIndex][i] = value;
                        return;
                    }
                }

                throw new DapperContextException("Colunn does not exists!");
            }

            Rows[rowIndex][columnName] = value;
        }
    }

    protected ITablePosition TablePosition
    {
        get
        {
            var positionHelper = new TablePosition();
            positionHelper.SaveData += (_, e) => { SaveData?.Invoke(this, e); };
            _positionHelper ??= positionHelper;
            return _positionHelper;
        }
    }

    public int RowCount => TablePosition.Count(Table);

    public DataState State { get; set; }

    [Browsable(false)]
    public int Position
    {
        get => TablePosition.Position;
        set => TablePosition.SetPosition(Table, value);
    }

    public DataRow AddNewRow()
    {
        var dataRow = NewRow();
        Rows.Add(dataRow);
        return dataRow;
    }

    bool IPosition.Bof => TablePosition.Bof(Table);

    public int Count()
    {
        return Rows.Count;
    }

    public int Delete()
    {
        return TablePosition.Delete(Table);
    }

    public int Delete(int pPosition)
    {
        return TablePosition.Delete(Table, pPosition);
    }

    bool IPosition.Eof => TablePosition.Eof(Table);

    int IPosition.GetAllowOverBy()
    {
        return TablePosition.GetAllowOverBy();
    }

    void IPosition.SetAllowOverBy(int value)
    {
        TablePosition.SetAllowOverBy(Table, value);
    }

    bool IPosition.SetPosition(int newPosition)
    {
        return TablePosition.SetPosition(Table, newPosition);
    }

    public bool MoveFirst()
    {
        return TablePosition.MoveFirst(Table);
    }

    public bool MoveLast()
    {
        return TablePosition.MoveLast(Table);
    }

    public bool MoveNext()
    {
        return TablePosition.MoveNext(Table);
    }

    public bool MovePrevious()
    {
        return TablePosition.MovePrevious(Table);
    }

    public bool MoveRelative(int offset)
    {
        return TablePosition.MoveRelative(Table, offset);
    }

    public bool MoveTo(int pPosition)
    {
        return TablePosition.MoveTo(Table, pPosition);
    }

    public event EventHandler<ValueEventArgs<int>>? SaveData;

    public event EventHandler? AfterSaveData;

    public event CancelEventHandler? BeforeSaveData;


    public void BeginEdit()
    {
        if (Position >= 0 && Rows.Count > Position)
        {
            Rows[Position].BeginEdit();
        }
    }

    public void CancelEdit()
    {
        if (Position >= 0 && Rows.Count > Position)
        {
            Rows[Position].CancelEdit();
        }
    }

    public bool ContainsColumn(string columnName)
    {
        if (_database?.ConvertNamesToUpperCase ?? false)
        {
            columnName = columnName.ToUpper();
            for (var i = 0; i < Columns.Count; i++)
            {
                if (Columns[i].ColumnName.ToUpper() == columnName)
                {
                    return true;
                }
            }

            return false;
        }

        return Columns.Contains(columnName);
    }

    public int Count(RowsCols dimension)
    {
        if (dimension == RowsCols.Rows)
        {
            return Rows.Count;
        }

        return Columns.Count;
    }

    public void EndEdit()
    {
        if (Position >= 0 && Rows.Count > Position)
        {
            Rows[Position].EndEdit();
        }
    }

    private int Find(params WritableTuple<string, object>[] columnsToSearch)
    {
        for (var i = 0; i < Rows.Count; i++)
        {
            var ok = true;
            for (var j = 0; j < columnsToSearch.Length; j++)
            {
                var columnName = columnsToSearch[j].Item1;
                var value = columnsToSearch[j].Item2 ?? DBNull.Value;
                var dataType = Columns[columnName]?.DataType;
                if (dataType == null || dataType.Compare(value, Rows[i][columnName]) != 0)
                {
                    ok = false;
                    break;
                }
            }

            if (ok)
            {
                return i;
            }
        }

        return -1;
    }

    public int Find(string columnName, object value)
    {
        var columnsToSearch = new[] { new WritableTuple<string, object>(columnName, value) };
        return Find(columnsToSearch);
    }

    public int FindKey(params object[] keyValues)
    {
        var context = ((DapperContext?)_database);
        var fieldNames = context?.Schema.ColumnNames[TableName].ToArray();

        var fieldTypes = context?.DapperSchema.GetColumnTypes(TableName);
        var primaryKeys = context?.DapperSchema.GetPrimaryKeyColumnNames(TableName).ToArray();
        var found = true;
        for (var i = 0; i < Rows.Count; i++)
        {
            for (var j = 0; j < keyValues.Length && j < primaryKeys?.Length; j++)
            {
                found = true;
                Type? type = null;
                for (var n = 0; n < fieldNames?.Length; n++)
                {
                    if (fieldNames[n] == primaryKeys[j])
                    {
                        type = fieldTypes?[n];
                        break;
                    }
                }

                if (type?.Compare(keyValues[j], Rows[i][primaryKeys[j]]) != 0)
                {
                    found = false;
                    break;
                }
            }

            if (found)
            {
                Position = i;
                return i;
            }
        }

        return -1;
    }

    public string GetTableNameWithQuotedIdentifiers()
    {
        return _database?.DatabaseModel.EncloseInIdentifiers(TableName)??TableName;
    }

    public int Locate(string columnName, object value)
    {
        Position = Find(columnName, value);
        return Position;
    }

    public static implicit operator DbDataReader(DataTableWithPositioning dataTableWithPositioning)
    {
        return new DataTableReader(dataTableWithPositioning.Table);
    }

    public event EventHandler? RowAddeded;

    public event EventHandler<DataRowChangeEventArgsAllowCancel>? RowChangedAllowCancel;

    public event EventHandler<DataRowChangeEventArgsAllowCancel>? RowChangingAllowCancel;

    public event EventHandler<DataRowChangeEventArgsAllowCancel>? RowDeletedAllowCancel;

    public event EventHandler<DataRowChangeEventArgsAllowCancel>? RowDeletingAllowCancel;

    public virtual int Save()
    {
        int tmp = 0;
        try
        {
            var ev = new CancelEventArgs();
            OnBeforeSaveData(ev);
            if (ev.Cancel)
            {
                return 0;
            }

            if (_database != null)
            {
                tmp = _database.Operations.SaveDataTable(Table);
            }

        }
        finally
        {
            OnAfterSaveData(EventArgs.Empty);
        }

        return tmp;
    }

    public virtual int Save(string tableName)
    {
        int tmp;
        try
        {
            var ev = new CancelEventArgs();
            OnBeforeSaveData(ev);
            if (ev.Cancel)
            {
                return 0;
            }

            tmp = _database?.Operations.SaveDataTable(Table) ?? 0;
        }
        finally
        {
            OnAfterSaveData(EventArgs.Empty);
        }

        return tmp;
    }

    protected virtual void OnAfterSaveData(EventArgs e)
    {
        AfterSaveData?.Invoke(this, e);
    }

    protected virtual void OnBeforeSaveData(CancelEventArgs e)
    {
        BeforeSaveData?.Invoke(this, e);
    }

    protected virtual void OnRowChanged(object sender, DataRowChangeEventArgs e)
    {
        var ev = new DataRowChangeEventArgsAllowCancel(e.Row, e.Action);
        RowChangedAllowCancel?.Invoke(this, ev);

        if (AutoSaveAsap)
        {
            Save();
        }

        State = DataState.Modified;
    }

    protected virtual void OnRowChanging(object sender, DataRowChangeEventArgs e)
    {
        var ev = new DataRowChangeEventArgsAllowCancel(e.Row, e.Action);
        RowChangingAllowCancel?.Invoke(this, ev);

        if (ev.Cancel)
        {
            Table.RejectChanges();
        }
    }

    protected virtual void OnRowDeleted(object sender, DataRowChangeEventArgs e)
    {
        var ev = new DataRowChangeEventArgsAllowCancel(e.Row, e.Action);
        RowDeletedAllowCancel?.Invoke(this, ev);

        if (AutoSaveAsap && !ev.Cancel)
        {
            Save();
        }

        State = DataState.Modified;
    }

    public bool AutoSaveAsap
    {
        get => field;
        set;
    }

    protected void OnRowDeleting(object sender, DataRowChangeEventArgs e)
    {
        var ev = new DataRowChangeEventArgsAllowCancel(e.Row, e.Action);
        RowDeletingAllowCancel?.Invoke(this, ev);

        if (ev.Cancel)
        {
            Table.RejectChanges();
        }
    }

    protected void OnTableNewRow(object sender, DataTableNewRowEventArgs e)
    {
        var ev = new DataTableNewRowEventArgsAllowCancel(e.Row);
        RowAddeded?.Invoke(this, ev);

        if (AutoSaveAsap && !ev.Cancel)
        {
            Save();
        }

        State = DataState.Modified;
    }
}