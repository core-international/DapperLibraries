using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;

namespace DependencyInjectionLibrary;

public class JsonConfigurationParser
{
    private JsonConfigurationParser() { }

    private readonly IDictionary<string, string> _data = 
        new SortedDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    private readonly Stack<string> _context = new();
    private string? _currentPath;

    public static IDictionary<string, string> Parse(string json) => 
        new JsonConfigurationParser().ParseJson(json);

    private IDictionary<string, string> ParseJson(string json)
    {
        _data.Clear();
        if (!string.IsNullOrEmpty(json))
        {
            var jsonConfig = JObject.Parse(json);

            VisitJObject(jsonConfig, string.Empty);
        }

        return _data;
    }

    private void VisitJObject(JObject? jObject, string prefix)
    {
        if (jObject != null)
        {
            foreach (var property in jObject.Properties())
            {
                if (!_data.ContainsKey(property.Name))
                {
                    _data.Add(property.Name, property.Value.ToString());
                }

                EnterContext(property.Name);
                VisitProperty(property, string.IsNullOrEmpty(prefix) ? property.Name : 
                    $"{prefix}:{property.Name}");
                ExitContext();
            }
        }
    }

    private void VisitProperty(JProperty property, string prefix)
    {
        VisitToken(property.Value, prefix);
    }

    private void VisitToken(JToken token, string prefix)
    {
        switch (token.Type)
        {
            case JTokenType.Object:
                VisitJObject(token.Value<JObject>(), prefix);
                break;

            case JTokenType.Array:
                VisitArray(token.Value<JArray>(), prefix);
                break;

            case JTokenType.Integer:
            case JTokenType.Float:
            case JTokenType.String:
            case JTokenType.Boolean:
            case JTokenType.Bytes:
            case JTokenType.Raw:
            case JTokenType.Null:
                VisitPrimitive(token.Value<JValue>());
                break;

            default:
                throw new FormatException("Unsupported JSON token");
        }
    }

    private void VisitArray(JArray? array, string prefix)
    {
        if (array != null)
        {
            for (var index = 0; index < array.Count; index++)
            {
                EnterContext(index.ToString());
                VisitToken(array[index], prefix);
                ExitContext();
            }
        }
    }

    private void VisitPrimitive(JValue? data)
    {
        var key = _currentPath;

        if (_data.ContainsKey(key!))
        {
            return;
        }

        if (key != null)
        {
            _data[key] = data?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
        }
    }

    private void EnterContext(string context)
    {
        _context.Push(context);
        _currentPath = ConfigurationPath.Combine(_context.Reverse());
    }

    private void ExitContext()
    {
        _context.Pop();
        _currentPath = ConfigurationPath.Combine(_context.Reverse());
    }
}