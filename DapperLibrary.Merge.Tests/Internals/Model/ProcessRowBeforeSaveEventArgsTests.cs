using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using DapperLibrary.Model;

namespace DapperLibrary.Merge.Tests.Model;

public class ProcessRowBeforeSaveEventArgsTests
{
    private DataRow CreateSampleRow()
    {
        var table = new DataTable("Test");
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("Name", typeof(string));

        var row = table.NewRow();
        row["Id"] = 1;
        row["Name"] = "John";
        return row;
    }

    [Fact]
    public void Constructor_AssignsAllProperties()
    {
        var row = CreateSampleRow();
        var parameters = new DbParameter[] { new SqlParameter("@x", 123) };
        var commandType = DmlCommandType.Update;
        var primaryKeys = new[] { "Id" };

        var args = new ProcessRowBeforeSaveEventArgs(
            row, parameters, "People", commandType, 5, primaryKeys);

        Assert.Equal(row, args.RowWithNewValues);
        Assert.Equal(parameters, args.FieldValues);
        Assert.Equal("People", args.TableName);
        Assert.Equal(commandType, args.CommandType);
        Assert.Equal(5, args.RowIndex);
        Assert.Equal(primaryKeys, args.PrimaryKeys);
    }

    [Fact]
    public void Constructor_AllowsNulls()
    {
        var row = CreateSampleRow();

        var args = new ProcessRowBeforeSaveEventArgs(
            row, null, null, DmlCommandType.Insert, 0, null);

        Assert.Equal(row, args.RowWithNewValues);
        Assert.Null(args.FieldValues);
        Assert.Null(args.TableName);
        Assert.Equal(DmlCommandType.Insert, args.CommandType);
        Assert.Equal(0, args.RowIndex);
        Assert.Null(args.PrimaryKeys);
    }

    [Fact]
    public void CopyConstructor_CopiesAllProperties()
    {
        var row = CreateSampleRow();
        var parameters = new DbParameter[] { new SqlParameter("@p", 55) };
        var primaryKeys = new[] { "Id", "Name" };

        var original = new ProcessRowBeforeSaveEventArgs(
            row, parameters, "Users", DmlCommandType.Delete, 9, primaryKeys);

        var copy = new ProcessRowBeforeSaveEventArgs(original);

        Assert.Equal(original.RowWithNewValues, copy.RowWithNewValues);
        Assert.Equal(original.FieldValues, copy.FieldValues);
        Assert.Equal(original.TableName, copy.TableName);
        Assert.Equal(original.CommandType, copy.CommandType);
        Assert.Equal(original.RowIndex, copy.RowIndex);
        Assert.Equal(original.PrimaryKeys, copy.PrimaryKeys);
    }

    [Fact]
    public void Properties_AreMutable()
    {
        var args = new ProcessRowBeforeSaveEventArgs(
            CreateSampleRow(), null, null, DmlCommandType.Insert, 0, null);

        var newRow = CreateSampleRow();
        var newParams = new DbParameter[] { new SqlParameter("@a", "test") };
        var newKeys = new[] { "Key" };

        args.RowWithNewValues = newRow;
        args.FieldValues = newParams;
        args.TableName = "NewTable";
        args.CommandType = DmlCommandType.Update;
        args.RowIndex = 7;
        args.PrimaryKeys = newKeys;

        Assert.Equal(newRow, args.RowWithNewValues);
        Assert.Equal(newParams, args.FieldValues);
        Assert.Equal("NewTable", args.TableName);
        Assert.Equal(DmlCommandType.Update, args.CommandType);
        Assert.Equal(7, args.RowIndex);
        Assert.Equal(newKeys, args.PrimaryKeys);
    }
}