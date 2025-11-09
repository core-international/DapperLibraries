using DapperLibrary.Model;

namespace DapperLibrary.Merge.Tests.Model;

public class TableMetaDataTests
{
    [Fact]
    public void Constructor_AssignsFieldNamesAndPrimaryKeys()
    {
        var fields = new[] { "Id", "Name", "Age" };
        var keys = new[] { "Id" };

        var metadata = new TableMetaData(fields, keys);

        Assert.Equal(fields, metadata.FieldNames);
        Assert.Equal(keys, metadata.PrimaryKeys);
    }

    [Fact]
    public void Properties_AreMutable()
    {
        var metadata = new TableMetaData(
            new[] { "A" },
            new[] { "Key1" });

        var newFields = new[] { "X", "Y" };
        var newKeys = new[] { "X" };

        metadata.FieldNames = newFields;
        metadata.PrimaryKeys = newKeys;

        Assert.Equal(newFields, metadata.FieldNames);
        Assert.Equal(newKeys, metadata.PrimaryKeys);
    }

    [Fact]
    public void Allows_EmptyArrays()
    {
        var metadata = new TableMetaData(
            new string[0],
            new string[0]);

        Assert.Empty(metadata.FieldNames);
        Assert.Empty(metadata.PrimaryKeys);
    }

    [Fact]
    public void Allows_NullValues_AssignedToProperties()
    {
        var metadata = new TableMetaData(
            new[] { "One" },
            new[] { "Two" });

        metadata.FieldNames = null!;
        metadata.PrimaryKeys = null!;

        Assert.Null(metadata.FieldNames);
        Assert.Null(metadata.PrimaryKeys);
    }

    [Fact]
    public void Constructor_StoresArraysByReference()
    {
        var fields = new[] { "A", "B" };
        var keys = new[] { "A" };

        var metadata = new TableMetaData(fields, keys);

        // mutate original arrays
        fields[0] = "Changed";
        keys[0] = "ChangedKey";

        // class should see same mutations (reference semantics)
        Assert.Equal("Changed", metadata.FieldNames[0]);
        Assert.Equal("ChangedKey", metadata.PrimaryKeys[0]);
    }
}