using System.Data;
using Newtonsoft.Json;

namespace PropertyBagLibrary.Test;

public class PropertyBagHelperTests
{
    [Fact]
    public void EnrichConsolidatedTableWithValuesFromLoadedTable_ModifiesTableCorrectly()
    {
        // Arrange
        var consolidatedTable = new DataTable();
        consolidatedTable.Columns.Add("PropertyBag", typeof(string));
        consolidatedTable.Columns.Add("ModifiedDate", typeof(DateTime));
        var consolidatedRow = consolidatedTable.NewRow();
        consolidatedRow["PropertyBag"] = "{}";
        consolidatedTable.Rows.Add(consolidatedRow);

        var loadedTable = new DataTable();
        loadedTable.Columns.Add("NewColumn", typeof(string));
        var loadedRow = loadedTable.NewRow();
        loadedRow["NewColumn"] = "NewValue";
        loadedTable.Rows.Add(loadedRow);

        var dateTime = DateTime.UtcNow;

        // Act
        var result = consolidatedTable.EnrichConsolidatedTableWithValuesFromLoadedTable(consolidatedRow, dateTime,
            loadedRow, "PropertyBag", "ModifiedDate");

        // Assert
        Assert.False(result);
        var propertyBag =
            JsonConvert.DeserializeObject<Dictionary<string, object>>(consolidatedRow["PropertyBag"].ToString()!);
        Assert.NotNull(propertyBag);
    }

    [Fact]
    public void EnrichPropertyBagWithNonAvailableProperties_ModifiesPropertyBagCorrectly()
    {
        // Arrange
        var consolidatedTable = new DataTable();
        consolidatedTable.Columns.Add("PropertyBag", typeof(string));
        consolidatedTable.Columns.Add("ModifiedDate", typeof(DateTime));
        var consolidatedRow = consolidatedTable.NewRow();
        consolidatedRow["PropertyBag"] = "{}";
        consolidatedTable.Rows.Add(consolidatedRow);

        var loadedTable = new DataTable();
        loadedTable.Columns.Add("NewColumn", typeof(string));
        var loadedRow = loadedTable.NewRow();
        loadedRow["NewColumn"] = "NewValue";
        loadedTable.Rows.Add(loadedRow);

        var dateTime = DateTime.UtcNow;

        // Act
        var result = consolidatedTable.EnrichPropertyBagWithNonAvailableProperties(consolidatedRow, dateTime, loadedRow,
            "PropertyBag", "ModifiedDate");

        // Assert
        Assert.True(result);
        var propertyBag =
            JsonConvert.DeserializeObject<Dictionary<string, object>>(consolidatedRow["PropertyBag"].ToString()!);
        Assert.NotNull(propertyBag);
        Assert.Equal("NewValue", propertyBag["NewColumn"]);
        Assert.Equal(dateTime, consolidatedRow["ModifiedDate"]);
    }

    [Fact]
    public void ManagePropertyBagProperties_ModifiesPropertiesCorrectly()
    {
        // Arrange
        var consolidatedTable = new DataTable();
        var column = new DataColumn("PropertyBag", typeof(string));
        consolidatedTable.Columns.Add(column);
        var consolidatedRow = consolidatedTable.NewRow();
        var loadedTable = new DataTable();
        column = new DataColumn("PropertyBag", typeof(string));
        loadedTable.Columns.Add(column);
        var loadedRow = loadedTable.NewRow();
        var dateTime = DateTime.UtcNow;
        var modifiedDateName = "ModifiedDate";

        consolidatedRow["PropertyBag"] = JsonConvert.SerializeObject(new Dictionary<string, object>
        {
            { "ExistingKey", "ExistingValue" }
        });

        loadedRow["PropertyBag"] = JsonConvert.SerializeObject(new Dictionary<string, object>
        {
            { "ExistingKey", "NewValue" },
            { "NewKey", "NewValue" }
        });

        // Act
        var result = consolidatedRow.ManagePropertyBagProperties(dateTime, loadedRow, column, modifiedDateName);

        // Assert
        Assert.True(result);
        var propertyBag =
            JsonConvert.DeserializeObject<Dictionary<string, object>>(consolidatedRow["PropertyBag"].ToString()!);
        Assert.NotNull(propertyBag);
        Assert.Equal("ExistingValue", propertyBag["ExistingKey"]);
        Assert.Equal("NewValue", propertyBag["NewKey"]);
    }

    [Fact]
    public void SavePatchedDictionaryToPropertyBag_SavesDictionaryCorrectly()
    {
        // Arrange
        var dataTable = new DataTable();
        var row = dataTable.NewRow();
        var column = new DataColumn("PropertyBag", typeof(string));
        dataTable.Columns.Add(column);
        var dictionary = new Dictionary<string, object>
        {
            { "Key", "Value" }
        };

        // Act
        row.SavePatchedDictionaryToPropertyBag(column, dictionary!);

        // Assert
        var propertyBag = JsonConvert.DeserializeObject<Dictionary<string, object>>(row["PropertyBag"].ToString()!);
        Assert.NotNull(propertyBag);
        Assert.Equal("Value", propertyBag["Key"]);
    }
}