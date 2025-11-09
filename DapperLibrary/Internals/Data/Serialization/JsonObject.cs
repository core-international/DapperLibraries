using System.Collections.Generic;

namespace DapperLibrary.Data.Serialization;
#if NETSTANDARD
using System.Collections.Generic;
using System.Text.Json;

internal class JsonObject : Dictionary<string, string>
{
    private readonly JsonSerializerOptions _options;

    public JsonObject(bool indented)
    {
        _options = new JsonSerializerOptions
        {
            WriteIndented = indented
        };
    }

    public override string ToString()
    {
        return JsonSerializer.Serialize(this, _options);
    }
}
#else
using Newtonsoft.Json;

internal class JsonObject : Dictionary<string, string>
{
    private readonly Formatting formatting;

    public JsonObject(Formatting formatting)
    {
        this.formatting = formatting;
    }

    public override string ToString()
    {
        return JsonConvert.SerializeObject(this, formatting);
    }
}
#endif