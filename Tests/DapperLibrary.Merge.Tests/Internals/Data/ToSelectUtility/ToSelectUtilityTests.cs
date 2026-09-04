using System.Data;
using DapperLibrary.Merge.Tests.TestHelpers;

namespace DapperLibrary.Merge.Tests.Data.ToSelectUtility;

[Collection("DapperLibrary.Merge.Tests")]
public class ToSelectUtilityTests
{
    [Fact]
    public void ToSelect_ReturnsSqlAndValues_WhenRowsExist()
    {
        // Arrange
        var wrapper = new TestWrapper
        {
            DataTable = new DataTable {TableName = "Table"}
        };
        wrapper.DataTable.Columns.Add("Id", typeof(int));
        var row = wrapper.DataTable.NewRow();
        row["Id"] = 1;
        wrapper.DataTable.Rows.Add(row);

        using var db = MockSqlServer.DbContexts.MockedSqlDapperContext.GetInstance();

        var util = new DapperLibrary.Data.ToSelectUtility.ToSelectUtility(wrapper);

        // Act
        var (sql, values) = util.ToSelect(db, false, false,true, "Id");

        // Assert
        Assert.Equal("SELECT  {?} [Id]", sql);
        Assert.NotNull(values);
        Assert.Single(values);
        Assert.Equal(1, values[0]);
    }

    [Fact]
    public void ToSelect_EmptyDataTable_AppendsWhere0Equals1_And_PassesNoRowsFlag()
    {
        // Arrange - empty table (no rows)
        var wrapper = new TestWrapper
        {
            DataTable = new DataTable(){TableName = "Table"}
        };
        wrapper.DataTable.Columns.Add("Id", typeof(int));

        using var db = MockSqlServer.DbContexts.MockedSqlDapperContext.GetInstance();

        var util = new DapperLibrary.Data.ToSelectUtility.ToSelectUtility(wrapper);

        // Act
        var (sql, values) = util.ToSelect(db, false, false, true, "Id");

        // Assert SQL appended with WHERE 0=1
        Assert.Equal("SELECT  NULL [Id] WHERE 0=1", sql);

        Assert.NotNull(values);
    }

    [Fact]
    public void ToSelectWithParameters_CallsCreateParameters_AndReturnsCreatedSql()
    {
        // Arrange
        var wrapper = new TestWrapper
        {
            DataTable = new DataTable() { TableName = "Table" }
        };
        wrapper.DataTable.Columns.Add("Name", typeof(string));
        var r = wrapper.DataTable.NewRow();
        r["Name"] = "x";
        wrapper.DataTable.Rows.Add(r);

        using var db = MockSqlServer.DbContexts.MockedSqlDapperContext.GetInstance();

        var util = new DapperLibrary.Data.ToSelectUtility.ToSelectUtility(wrapper);

        // Act
        var (resultSql, dbParameters) = util.ToSelectWithParameters(db!, "Name");

        // Assert
        Assert.Equal("SELECT  @Par0 [Name]", resultSql);
        Assert.NotNull(dbParameters);
        Assert.NotEmpty(dbParameters);
    }
}