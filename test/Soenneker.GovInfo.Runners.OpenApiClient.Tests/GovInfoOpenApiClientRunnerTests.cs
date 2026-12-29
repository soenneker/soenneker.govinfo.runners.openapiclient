using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Soenneker.GovInfo.Runners.OpenApiClient.Utils;

namespace Soenneker.GovInfo.Runners.OpenApiClient.Tests;

public sealed class GovInfoOpenApiClientRunnerTests
{
    [Test]
    public async Task SuppliesMissingServerAndRetainsCustomHost()
    {
        JsonObject document = GovInfoSpecification.Parse("""{"servers":[{"url":""}]}""");
        await Assert.That(document["servers"]![0]!["url"]!.GetValue<string>()).IsEqualTo("https://api.govinfo.gov");
        JsonObject custom = GovInfoSpecification.Parse("""{"servers":[{"url":"https://example.invalid"}]}""");
        await Assert.That(custom["servers"]![0]!["url"]!.GetValue<string>()).IsEqualTo("https://example.invalid");
    }
}
