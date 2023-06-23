using System.Collections;
using System.Collections.Generic;
using CoreLibrary.Extensions.BaseTypes;
using CoreLibrary.Extensions.StringManipulation;

namespace DapperLibrary.Internals.Model;

internal class CollectionWrapper<T>
{
    protected readonly IEnumerable ObjectToWrap;

    protected List<T> List;

    protected CollectionWrapper(IEnumerable objectToWrap)
    {
        ObjectToWrap = objectToWrap;
    }

    public virtual int Count => EnsureList().Count;

    public T this[int index]
    {
        get => EnsureList()[index];
        set => EnsureList()[index] = value;
    }

    public static CollectionWrapper<T> Create(IEnumerable objectToWrap)
    {
        if (objectToWrap == null)
        {
            return null;
        }

        return new CollectionWrapper<T>(objectToWrap);
    }

    public List<T> EnsureList()
    {
        return List ?? (List = ObjectToWrap.ToList<T>());
    }

    public override string ToString()
    {
        return EnsureList().FormatAsJson();
    }
}