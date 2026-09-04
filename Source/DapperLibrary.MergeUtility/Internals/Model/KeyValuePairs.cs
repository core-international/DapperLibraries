using DapperLibrary.Base;

namespace DapperLibrary.Model;

internal static class KeyValuePairs
{
    public class List
    {
        private readonly string _list;

        public List(string? value)
        {
            _list = (value ?? string.Empty).ToLower();
            while (_list.Contains(new[] { " =", "= " }))
            {
                _list = _list.Replace(" =", "=").Replace("= ", "=");
            }
        }

        public bool GetBoolean(string value, bool? defaultValue = null)
        {
            value = value.ToLower();
            if (_list.Contains(value))
            {
                return _list.Contains($"{value}=true");
            }

            return defaultValue ?? false;
        }
    }
}