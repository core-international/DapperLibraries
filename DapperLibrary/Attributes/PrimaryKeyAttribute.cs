using System;

namespace DapperLibrary.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public class PrimaryKeyAttribute : Attribute
{
    public int Index { get; }

    public PrimaryKeyAttribute()
    {
    }

    public PrimaryKeyAttribute(int index)
    {
        if (index < 0)
        {
            throw new ArgumentNullException(nameof(index));
        }
        Index = index;
    }
}