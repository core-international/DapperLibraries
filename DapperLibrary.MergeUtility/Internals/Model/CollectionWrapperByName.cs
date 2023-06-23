using System;
using System.Collections;
using System.Collections.Generic;
using CoreLibrary.Extensions.BaseTypes;
using CoreLibrary.Extensions.StringManipulation;

namespace DapperLibrary.Internals.Model;

internal class CollectionWrapperByName<T> : CollectionWrapper<T>
{
    private readonly Func<object, T> _elementSelector;

    private readonly Func<object, string> _keySelector;

    private Dictionary<string, T> _dictionary;

    private CollectionWrapperByName(IEnumerable objectToWrap, Func<object, string> keySelector,
        Func<object, T> elementSelector) : base(objectToWrap)
    {
        _keySelector = keySelector;
        _elementSelector = elementSelector;
    }

    public override int Count
    {
        get
        {
            if (_dictionary == null)
            {
                return base.Count;
            }

            return EnsureDictionary().Count;
        }
    }

    public T this[string index]
    {
        get => EnsureDictionary()[index];
        set => EnsureDictionary()[index] = value;
    }

    public static CollectionWrapperByName<T> Create(IEnumerable objectToWrap, Func<object, string> keySelector,
        Func<object, T> elementSelector)
    {
        if (objectToWrap == null)
        {
            return null;
        }

        return new CollectionWrapperByName<T>(objectToWrap, keySelector, elementSelector);
    }

    public Dictionary<string, T> EnsureDictionary()
    {
        return _dictionary ?? (_dictionary = ObjectToWrap.ToDictionary(_keySelector, _elementSelector));
    }

    public override string ToString()
    {
        return EnsureDictionary().FormatAsJson();
    }
}