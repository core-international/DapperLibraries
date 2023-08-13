using System.Collections.Generic;
using Newtonsoft.Json;

namespace DapperLibrary.Data;

internal class JsonArray : List<JsonObject>
{
    public string ToString(Formatting formatting)
    {
        return JsonConvert.SerializeObject(this, formatting);
    }
}