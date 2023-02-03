using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;

namespace DependencyInjectionLibrary.Utility
{
    /// <summary>
    /// Class JsonConfigurationParser.
    /// </summary>
    public class JsonConfigurationParser
    {
        /// <summary>
        /// Prevents a default instance of the <see cref="JsonConfigurationParser"/> class from being created.
        /// </summary>
        private JsonConfigurationParser() { }

        /// <summary>
        /// The data
        /// </summary>
        private readonly IDictionary<string, string> _data = new SortedDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        /// <summary>
        /// The context
        /// </summary>
        private readonly Stack<string> _context = new Stack<string>();
        /// <summary>
        /// The current path
        /// </summary>
        private string? _currentPath;

        /// <summary>
        /// Parses the specified json.
        /// </summary>
        /// <param name="json">The json.</param>
        /// <returns>IDictionary&lt;System.String, System.String&gt;.</returns>
        public static IDictionary<string, string> Parse(string json) => new JsonConfigurationParser().ParseJson(json);

        /// <summary>
        /// Parses the json.
        /// </summary>
        /// <param name="json">The json.</param>
        /// <returns>IDictionary&lt;System.String, System.String&gt;.</returns>
        private IDictionary<string, string> ParseJson(string json)
        {
            _data.Clear();
            if (!string.IsNullOrEmpty(json))
            {
                var jsonConfig = JObject.Parse(json);

                VisitJObject(jsonConfig, "");
            }

            return _data;
        }

        /// <summary>
        /// Visits the j object.
        /// </summary>
        /// <param name="jObject">The j object.</param>
        /// <param name="prefix">The prefix.</param>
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
                    VisitProperty(property, string.IsNullOrEmpty(prefix) ? property.Name : $"{prefix}:{property.Name}");
                    ExitContext();
                }
            }
        }

        /// <summary>
        /// Visits the property.
        /// </summary>
        /// <param name="property">The property.</param>
        /// <param name="prefix">The prefix.</param>
        private void VisitProperty(JProperty property, string prefix)
        {
            VisitToken(property.Value, prefix);
        }

        /// <summary>
        /// Visits the token.
        /// </summary>
        /// <param name="token">The token.</param>
        /// <param name="prefix">The prefix.</param>
        /// <exception cref="System.FormatException">Unsupported JSON token</exception>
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

        /// <summary>
        /// Visits the array.
        /// </summary>
        /// <param name="array">The array.</param>
        /// <param name="prefix">The prefix.</param>
        private void VisitArray(JArray? array, string prefix)
        {
            if (array != null)
            {
                for (int index = 0; index < array.Count; index++)
                {
                    EnterContext(index.ToString());
                    VisitToken(array[index], prefix);
                    ExitContext();
                }
            }
        }

        /// <summary>
        /// Visits the primitive.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <exception cref="System.FormatException">Duplicate Key</exception>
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

        /// <summary>
        /// Enters the context.
        /// </summary>
        /// <param name="context">The context.</param>
        private void EnterContext(string context)
        {
            _context.Push(context);
            _currentPath = ConfigurationPath.Combine(_context.Reverse());
        }

        /// <summary>
        /// Exits the context.
        /// </summary>
        private void ExitContext()
        {
            _context.Pop();
            _currentPath = ConfigurationPath.Combine(_context.Reverse());
        }
    }
}
