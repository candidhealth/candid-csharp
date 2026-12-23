using global::Candid.Net.Test.Unit.MockServer;
using NUnit.Framework;

namespace Candid.Net.Test.Unit.MockServer.PreEncounter.OrganizationExternalProviders.V1;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ReactivateTest : BaseMockServerTest
{
    [global::NUnit.Framework.Test]
    public void MockServerTest()
    {
        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath(
                        "/organization-external-providers/v1/d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32/version"
                    )
                    .UsingPatch()
            )
            .RespondWith(WireMock.ResponseBuilders.Response.Create().WithStatusCode(200));

        Assert.DoesNotThrowAsync(async () =>
            await Client.PreEncounter.OrganizationExternalProviders.V1.ReactivateAsync(
                "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                "version"
            )
        );
    }
}
