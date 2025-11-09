using System.Data;
using DapperLibrary.Data;
using Newtonsoft.Json;

namespace PropertyBagLibrary.Test;

public class DataTableJsonExtensionTests
{
    [Fact]
    public void ConvertNonMandatoryColumnsToPropertyBag_NoNonMandatoryColumns_ReturnsTrue()
    {
        // Arrange
        var dataTable = new DataTable();
        dataTable.Columns.Add("Id", typeof(int));
        dataTable.Columns.Add("Name", typeof(string));

        var mandatoryFields = new[] { "Id", "Name" };
        var propertyBagColumnName = "PropertyBag";

        // Act
        var result = dataTable.ConvertNonMandatoryColumnsToPropertyBag(mandatoryFields, propertyBagColumnName);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void ConvertNonMandatoryColumnsToPropertyBag_WithNonMandatoryColumns_CreatesPropertyBag()
    {
        // Arrange
        var dataTable = new DataTable();
        dataTable.Columns.Add("Id", typeof(int));
        dataTable.Columns.Add("Name", typeof(string));
        dataTable.Columns.Add("Age", typeof(int));

        var row = dataTable.NewRow();
        row["Id"] = 1;
        row["Name"] = "John Doe";
        row["Age"] = 30;
        dataTable.Rows.Add(row);

        var mandatoryFields = new[] { "Id", "Name" };
        var propertyBagColumnName = "PropertyBag";

        // Act
        var result = dataTable.ConvertNonMandatoryColumnsToPropertyBag(mandatoryFields, propertyBagColumnName);

        // Assert
        Assert.True(result);
        Assert.True(dataTable.Columns.Contains(propertyBagColumnName));

        var propertyBag = JsonConvert.DeserializeObject<Dictionary<string, object>>(dataTable.Rows[0][propertyBagColumnName].ToString()!);
        Assert.NotNull(propertyBag);
        Assert.True(propertyBag.ContainsKey("Age"));
        Assert.Equal((long)30, propertyBag["Age"]);
    }

    [Fact]
    public void ConvertNonMandatoryColumnsToPropertyBag_AdditionalColumnsToAdd_AddsColumns()
    {
        // Arrange
        var dataTable = new DataTable();
        dataTable.Columns.Add("Id", typeof(int));
        dataTable.Columns.Add("Name", typeof(string));
        dataTable.Columns.Add("NewColumn", typeof(string));
        var additionalColumns = new[]
        {
            new ColumnDefinition("NewColumn", typeof(string))
        };

        var mandatoryFields = new[] { "Id", "Name" };
        var propertyBagColumnName = "PropertyBag";

        // Act
        var result = dataTable.ConvertNonMandatoryColumnsToPropertyBag(mandatoryFields, propertyBagColumnName, additionalColumns);

        // Assert
        Assert.True(result);
        Assert.True(!dataTable.Columns.Contains("NewColumn"));
    }

    [Fact]
    public void ConvertNonMandatoryColumnsToPropertyBag_WithExistingPropertyBag_UpdatesPropertyBag()
    {
        // Arrange
        var dataTable = new DataTable();
        dataTable.Columns.Add("Id", typeof(int));
        dataTable.Columns.Add("Name", typeof(string));
        dataTable.Columns.Add("PropertyBag", typeof(string));

        var row = dataTable.NewRow();
        row["Id"] = 1;
        row["Name"] = "John Doe";
        row["PropertyBag"] = JsonConvert.SerializeObject(new Dictionary<string, object> { { "Age", 30 } });
        dataTable.Rows.Add(row);

        var mandatoryFields = new[] { "Id", "Name" };
        var propertyBagColumnName = "PropertyBag";

        // Act
        var result = dataTable.ConvertNonMandatoryColumnsToPropertyBag(mandatoryFields, propertyBagColumnName);

        // Assert
        Assert.True(result);
        var value = dataTable.Rows[0][propertyBagColumnName].ToString();
        var propertyBag = JsonConvert.DeserializeObject<Dictionary<string, object>>(value!);
        Assert.NotNull(propertyBag);
        Assert.True(propertyBag.ContainsKey("Age"));
        var i = (long) propertyBag["Age"];
        Assert.True(30==i);
    }

    [Fact]
    public void ConvertNonMandatoryColumnsToPropertyBag_RemoveColumns_Success()
    {
        // Arrange
        var dataTable = new DataTable();
        dataTable.Columns.Add("Id", typeof(int));
        dataTable.Columns.Add("Name", typeof(string));
        dataTable.Columns.Add("Age", typeof(int));

        var row = dataTable.NewRow();
        row["Id"] = 1;
        row["Name"] = "John Doe";
        row["Age"] = 30;
        dataTable.Rows.Add(row);

        var mandatoryFields = new[] { "Id", "Name" };
        var propertyBagColumnName = "PropertyBag";

        // Act
        var result = dataTable.ConvertNonMandatoryColumnsToPropertyBag(mandatoryFields, propertyBagColumnName);

        // Assert
        Assert.True(result);
        Assert.False(dataTable.Columns.Contains("Age"));
    }
}