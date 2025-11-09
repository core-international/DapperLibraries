using System.Collections;
using System.Data.Common;

#pragma warning disable CS8764 

namespace DapperLibrary.Tests.TestHelpers;

internal class FakeDbParameterCollection : DbParameterCollection
{
    private readonly List<DbParameter?> _parameters = new();

    public override int Add(object value)
    {
        _parameters.Add((DbParameter)value);
        return _parameters.Count - 1;
    }

    public override void AddRange(Array values)
    {
        throw new NotImplementedException();
    }

#if NET48
    public override void CopyTo(Array? array, int index)
    {
        throw new NotImplementedException();
    }
#else
    public override void CopyTo(Array array, int index)
    {
        throw new NotImplementedException();
    }
#endif

    public override int Count => _parameters.Count;
    public override object SyncRoot => new();

#if NET48
    public override IEnumerator GetEnumerator() => _parameters.GetEnumerator();
#else
    public override IEnumerator<DbParameter> GetEnumerator() => _parameters.GetEnumerator();
#endif
    protected override DbParameter? GetParameter(int index) => _parameters[index];
    protected override DbParameter? GetParameter(string parameterName) =>
        _parameters.FirstOrDefault(p => p != null && p.ParameterName == parameterName);

    protected override void SetParameter(int index, DbParameter value) => _parameters[index] = value;
    protected override void SetParameter(string parameterName, DbParameter value)
    {
        var i = _parameters.FindIndex(p => p != null && p.ParameterName == parameterName);
        if (i >= 0) _parameters[i] = value;
    }

    public override bool Contains(object? value) => _parameters.Contains((DbParameter?)value);
    public override bool Contains(string value) => _parameters.Any(p => p != null && p.ParameterName == value);
    public override int IndexOf(object? value) => _parameters.IndexOf((DbParameter?)value);
    public override void Insert(int index, object value)
    {
        throw new NotImplementedException();
    }

    public override int IndexOf(string parameterName) =>
        _parameters.FindIndex(p => p != null && p.ParameterName == parameterName);
    public override void Clear() => _parameters.Clear();
    public override void Remove(object value) => _parameters.Remove((DbParameter)value);
    public override void RemoveAt(int index) => _parameters.RemoveAt(index);
    public override void RemoveAt(string parameterName)
    {
        var p = _parameters.FirstOrDefault(p => p != null && p.ParameterName == parameterName);
        if (p != null) _parameters.Remove(p);
    }

    public List<DbParameter?> ToList() => _parameters.ToList();
}