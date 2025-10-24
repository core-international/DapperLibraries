using System.Collections.Generic;
using Newtonsoft.Json;

namespace DapperLibrary.Data;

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