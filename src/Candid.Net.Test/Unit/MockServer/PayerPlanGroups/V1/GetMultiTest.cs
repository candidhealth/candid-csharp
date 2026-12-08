using global::Candid.Net.PayerPlanGroups.V1;
using global::Candid.Net.Test.Unit.MockServer;
using global::Candid.Net.Test.Utils;
using NUnit.Framework;

namespace Candid.Net.Test.Unit.MockServer.PayerPlanGroups.V1;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class GetMultiTest : BaseMockServerTest
{
    [global::NUnit.Framework.Test]
    public async global::System.Threading.Tasks.Task MockServerTest()
    {
        const string mockResponse = """
            {
              "items": [
                {
                  "payer_plan_group_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                  "payer": {
                    "payer_uuid": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                    "payer_id": "payer_id",
                    "payer_name": "payer_name",
                    "availity_payer_name": "availity_payer_name",
                    "availity_claims_payer_id": "availity_claims_payer_id",
                    "availity_eligibility_id": "availity_eligibility_id",
                    "availity_remittance_payer_id": "availity_remittance_payer_id",
                    "street_address": {
                      "zip_plus_four_code": "zip_plus_four_code",
                      "address1": "address1",
                      "address2": "address2",
                      "city": "city",
                      "state": "AA",
                      "country": "country",
                      "administrative_area": "administrative_area",
                      "zip_code": "zip_code"
                    }
                  },
                  "is_active": true,
                  "organization_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                  "plan_group_name": "plan_group_name",
                  "payer_uuid": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                  "plan_type": "09"
                },
                {
                  "payer_plan_group_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                  "payer": {
                    "payer_uuid": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                    "payer_id": "payer_id",
                    "payer_name": "payer_name",
                    "availity_payer_name": "availity_payer_name",
                    "availity_claims_payer_id": "availity_claims_payer_id",
                    "availity_eligibility_id": "availity_eligibility_id",
                    "availity_remittance_payer_id": "availity_remittance_payer_id",
                    "street_address": {
                      "zip_plus_four_code": "zip_plus_four_code",
                      "address1": "address1",
                      "address2": "address2",
                      "city": "city",
                      "state": "AA",
                      "country": "country",
                      "administrative_area": "administrative_area",
                      "zip_code": "zip_code"
                    }
                  },
                  "is_active": true,
                  "organization_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                  "plan_group_name": "plan_group_name",
                  "payer_uuid": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                  "plan_type": "09"
                }
              ],
              "prev_page_token": "prev_page_token",
              "next_page_token": "next_page_token"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/api/payer-plan-groups/v1")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.PayerPlanGroups.V1.GetMultiAsync(
            new PayerPlanGroupGetMultiRequest()
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
