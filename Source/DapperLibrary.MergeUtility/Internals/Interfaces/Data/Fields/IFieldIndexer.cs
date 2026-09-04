
using System.Collections.Generic;

namespace DapperLibrary.Interfaces.Data.Fields;

internal interface IFieldIndexer<T> : IEnumerable<T>
{
    T this[string fieldName] { get; }

    T this[int index] { get; }

    T this[string tableName, string fieldName] { get; }

    T[] ToArray();
}