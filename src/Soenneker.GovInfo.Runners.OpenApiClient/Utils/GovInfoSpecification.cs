using System.Text.Json.Nodes;

namespace Soenneker.GovInfo.Runners.OpenApiClient.Utils;

internal static class GovInfoSpecification
{
    public static JsonObject Parse(string source)
    {
        JsonObject document = JsonNode.Parse(source)!.AsObject();
        // GovInfo's document specifies an empty relative server URL.
        if (document["servers"] is not JsonArray { Count: > 0 } servers || string.IsNullOrWhiteSpace(servers[0]?["url"]?.GetValue<string>()))
            document["servers"] = new JsonArray(new JsonObject { ["url"] = "https://api.govinfo.gov" });
        return document;
    }
}
