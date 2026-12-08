using global::Candid.Net.PreEncounter.EligibilityChecks.V1;
using global::Candid.Net.Test.Unit.MockServer;
using global::Candid.Net.Test.Utils;
using NUnit.Framework;

namespace Candid.Net.Test.Unit.MockServer.PreEncounter.EligibilityChecks.V1;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class MbiLookupTest : BaseMockServerTest
{
    [global::NUnit.Framework.Test]
    public async global::System.Threading.Tasks.Task MockServerTest()
    {
        const string requestJson = """
            {
              "provider": {
                "npi": "npi"
              },
              "subscriber": {
                "first_name": "first_name",
                "last_name": "last_name",
                "date_of_birth": "date_of_birth"
              }
            }
            """;

        const string mockResponse = """
            {
              "mbi": "mbi",
              "part_a_status": "part_a_status",
              "part_a_effective_date": "2023-01-15",
              "part_b_status": "part_b_status",
              "part_b_effective_date": "2023-01-15",
              "medicare_advantage_plan": "medicare_advantage_plan",
              "errors": [
                {
                  "field?": "field?",
                  "description?": "description?",
                  "location?": "location?",
                  "possibleResolutions?": "possibleResolutions?",
                  "code?": "code?",
                  "followupAction?": "followupAction?"
                },
                {
                  "field?": "field?",
                  "description?": "description?",
                  "location?": "location?",
                  "possibleResolutions?": "possibleResolutions?",
                  "code?": "code?",
                  "followupAction?": "followupAction?"
                }
              ],
              "raw_response": {
                "key": "value"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/eligibility-checks/v1/mbi-lookup")
                    .UsingPost()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.PreEncounter.EligibilityChecks.V1.MbiLookupAsync(
            new MbiLookupRequest
            {
                Provider = new MbiLookupProvider { Npi = "npi" },
                Subscriber = new MbiLookupSubscriber
                {
                    FirstName = "first_name",
                    LastName = "last_name",
                    DateOfBirth = "date_of_birth",
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
