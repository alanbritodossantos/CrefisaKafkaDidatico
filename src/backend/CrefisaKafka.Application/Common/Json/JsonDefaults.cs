using System.Text.Json;

namespace CrefisaKafka.Application.Common.Json;

public static class JsonDefaults
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = false
    };
}
