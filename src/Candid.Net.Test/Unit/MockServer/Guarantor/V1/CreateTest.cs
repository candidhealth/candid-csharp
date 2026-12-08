using global::Candid.Net.Commons;
using global::Candid.Net.Guarantor.V1;
using global::Candid.Net.Test.Unit.MockServer;
using global::Candid.Net.Test.Utils;
using NUnit.Framework;

namespace Candid.Net.Test.Unit.MockServer.Guarantor.V1;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CreateTest : BaseMockServerTest
{
    [global::NUnit.Framework.Test]
    public async global::System.Threading.Tasks.Task MockServerTest()
    {
        const string requestJson = """
            {
              "first_name": "first_name",
              "last_name": "last_name",
              "external_id": "external_id",
              "address": {
                "address1": "address1",
                "city": "city",
                "state": "AA",
                "zip_code": "zip_code"
              }
            }
            """;

        const string mockResponse = """
            {
              "guarantor_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
              "phone_numbers": [
                {
                  "number": "number",
                  "type": "Home"
                },
                {
                  "number": "number",
                  "type": "Home"
                }
              ],
              "phone_consent": true,
              "email": "email",
              "email_consent": true,
              "auto_charge_consent": true,
              "first_name": "first_name",
              "last_name": "last_name",
              "external_id": "external_id",
              "date_of_birth": "2023-01-15",
              "address": {
                "zip_plus_four_code": "zip_plus_four_code",
                "address1": "address1",
                "address2": "address2",
                "city": "city",
                "state": "AA",
                "country": "country",
                "administrative_area": "administrative_area",
                "zip_code": "zip_code"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/api/guarantors/v1/d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32")
                    .UsingPost()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Guarantor.V1.CreateAsync(
            "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
            new GuarantorCreate
            {
                FirstName = "first_name",
                LastName = "last_name",
                ExternalId = "external_id",
                Address = new StreetAddressShortZip
                {
                    Address1 = "address1",
                    City = "city",
                    State = State.Aa,
                    ZipCode = "zip_code",
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
