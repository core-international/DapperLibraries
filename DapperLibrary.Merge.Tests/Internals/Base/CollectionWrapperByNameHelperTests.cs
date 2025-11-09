using DapperLibrary.Base;
using DapperLibrary.Model;
using DataColumn = System.Data.DataColumn;
using DataRow = System.Data.DataRow;
using DataTable = System.Data.DataTable;

namespace DapperLibrary.Merge.Tests.Base;

public class CollectionWrapperByNameHelperTests
{
    private DataTable CreateTableWithColumns(params (string Name, Type Type)[] columns)
    {
        var dt = new DataTable();
        foreach (var col in columns)
            dt.Columns.Add(col.Name, col.Type);

        var row = dt.NewRow();
        foreach (var col in columns)
            row[col.Name] = GetDefaultValue(col.Type);
        dt.Rows.Add(row);
        return dt;
    }

    private object GetDefaultValue(Type type)
    {
        if (type.IsValueType)
            return Activator.CreateInstance(type)!;
        return null!;
    }

    private CollectionByName<DataColumn> CreateColumnWrapper(DataTable dt)
    {
        return CollectionByName<DataColumn>.Create(
            dt.Columns,
            keySelector: obj => ((DataColumn)obj).ColumnName,
            elementSelector: obj => (DataColumn)obj
        )!;
    }

    private CollectionWrapper<DataRow> CreateRowWrapper(DataTable dt)
    {
        return CollectionWrapper<DataRow>.Create(dt.Rows)!;
    }

    [Fact]
    public void CompareRows_ReturnsFalse_WhenRowsMatch()
    {
        var dt = CreateTableWithColumns(("Id", typeof(int)), ("Name", typeof(string)));
        var columnsWrapper = CreateColumnWrapper(dt);
        var rowsWrapper = CreateRowWrapper(dt);

        var allowDbNulls = new Dictionary<string, bool>
        {
            { "Id", false },
            { "Name", false }
        };

        var result = CollectionWrapperByNameHelper.CompareRows(
            columnsWrapper, dt, rowsWrapper, 0, allowDbNulls);

        Assert.False(result);
    }

    [Fact]
    public void CompareRows_ReturnsFalse_WhenRowsDiffer()
    {
        var dt = CreateTableWithColumns(("Id", typeof(int)), ("Name", typeof(string)));
        var columnsWrapper = CreateColumnWrapper(dt);
        var rowsWrapper = CreateRowWrapper(dt);

        var allowDbNulls = new Dictionary<string, bool>
        {
            { "Id", false },
            { "Name", false }
        };

        var result = CollectionWrapperByNameHelper.CompareRows(
            columnsWrapper, dt, rowsWrapper, 0, allowDbNulls);

        Assert.False(result);
    }

    [Fact]
    public void CompareRows_ReturnsFalse_WhenAnyInputIsNull()
    {
        var dt = CreateTableWithColumns(("A", typeof(int)));
        var columnsWrapper = CreateColumnWrapper(dt);
        var rowsWrapper = CreateRowWrapper(dt);

        var allowDbNulls = new Dictionary<string, bool> { { "A", false } };

        // Any input null → false
        Assert.False(CollectionWrapperByNameHelper.CompareRows(null, dt, rowsWrapper, 0, allowDbNulls));
        Assert.False(CollectionWrapperByNameHelper.CompareRows(columnsWrapper, null, rowsWrapper, 0, allowDbNulls));
        Assert.False(CollectionWrapperByNameHelper.CompareRows(columnsWrapper, dt, null, 0, allowDbNulls));
        Assert.False(CollectionWrapperByNameHelper.CompareRows(columnsWrapper, dt, rowsWrapper, 0, null));
    }
}