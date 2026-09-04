using System.Collections.Generic;

namespace DapperLibrary.DbContexts.Data;

public class KeyValueModel
{
    public string Key { get; }
    public string Value { get; }

    public KeyValueModel(string key, string value)
    {
        Key = key;
        Value = value;
    }

    public override string ToString()
    {
        return $"{{ Key = {Key}, Value = {Value} }}";
    }

    public override bool Equals(object? value)
    {
        return value is KeyValueModel other && EqualityComparer<string>.Default.Equals(other.Key, Key) && EqualityComparer<string>.Default.Equals(other.Value, Value);
    }

    public override int GetHashCode()
    {
        var hash = 0x7a2f0b42;
        hash = -1521134295 * hash + EqualityComparer<string>.Default.GetHashCode(Key);
        return -1521134295 * hash + EqualityComparer<string>.Default.GetHashCode(Value);
    }
}