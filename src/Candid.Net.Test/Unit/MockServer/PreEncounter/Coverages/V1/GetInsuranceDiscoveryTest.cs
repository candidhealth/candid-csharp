using global::Candid.Net.Test.Unit.MockServer;
using global::Candid.Net.Test.Utils;
using NUnit.Framework;

namespace Candid.Net.Test.Unit.MockServer.PreEncounter.Coverages.V1;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class GetInsuranceDiscoveryTest : BaseMockServerTest
{
    [global::NUnit.Framework.Test]
    public async global::System.Threading.Tasks.Task MockServerTest()
    {
        const string mockResponse = """
            {
              "metadata": {
                "check_id": "check_id",
                "status": "PENDING",
                "initiated_by": "initiated_by",
                "initiated_at": "2024-01-15T09:30:00.000Z"
              },
              "response": {
                "discovery_id": "discovery_id",
                "status": "PENDING",
                "items": [
                  {
                    "key": "value"
                  },
                  {
                    "key": "value"
                  }
                ],
                "parsed_items": [
                  {
                    "confidence": {
                      "level": "REVIEW_NEEDED",
                      "reason": "reason"
                    },
                    "eligibility_status": "ACTIVE",
                    "plan_metadata": {
                      "payer_name": "payer_name",
                      "insurance_type": "insurance_type",
                      "insurance_type_code": "insurance_type_code",
                      "plan_name": "plan_name",
                      "member_id": "member_id",
                      "group_number": "group_number",
                      "start_date": "2023-01-15",
                      "end_date": "2023-01-15",
                      "plan_dates": [],
                      "subscriber": {},
                      "dependent": {},
                      "trading_partner": "trading_partner"
                    },
                    "benefits": {
                      "plan_coverage": {},
                      "service_specific_coverage": [],
                      "benefits_related_entities": [
                        {},
                        {}
                      ],
                      "non_covered_details": [],
                      "notes": "notes",
                      "autoUpdatedEligibilityCheckId": "autoUpdatedEligibilityCheckId"
                    },
                    "other_coverages": [
                      {
                        "kind": "MEDICARE_PART_A",
                        "payer_order": "PRIMARY",
                        "insurance_type_code": "insurance_type_code",
                        "entity_name": "entity_name",
                        "entity_role": "entity_role",
                        "entity_identification": "entity_identification",
                        "entity_identification_value": "entity_identification_value",
                        "service_type_codes": [],
                        "policy_number": "policy_number",
                        "member_id": "member_id",
                        "start_date": "2023-01-15",
                        "end_date": "2023-01-15",
                        "notes": []
                      },
                      {
                        "kind": "MEDICARE_PART_A",
                        "payer_order": "PRIMARY",
                        "insurance_type_code": "insurance_type_code",
                        "entity_name": "entity_name",
                        "entity_role": "entity_role",
                        "entity_identification": "entity_identification",
                        "entity_identification_value": "entity_identification_value",
                        "service_type_codes": [],
                        "policy_number": "policy_number",
                        "member_id": "member_id",
                        "start_date": "2023-01-15",
                        "end_date": "2023-01-15",
                        "notes": []
                      }
                    ],
                    "medicaid_fields": {
                      "eligibility_category": {
                        "category": "SSI",
                        "raw_text": "raw_text",
                        "source": "PLAN_INFORMATION"
                      },
                      "is_expansion_adult": true,
                      "is_dual_eligible": true,
                      "is_qmb": true,
                      "renewal_date": "2023-01-15",
                      "renewal_date_source": "NOTE"
                    },
                    "medicare_id": {
                      "value": "value",
                      "source": "PLAN_INFORMATION_HIC_NUMBER"
                    },
                    "plan_type": "STATE_MEDICAID"
                  },
                  {
                    "confidence": {
                      "level": "REVIEW_NEEDED",
                      "reason": "reason"
                    },
                    "eligibility_status": "ACTIVE",
                    "plan_metadata": {
                      "payer_name": "payer_name",
                      "insurance_type": "insurance_type",
                      "insurance_type_code": "insurance_type_code",
                      "plan_name": "plan_name",
                      "member_id": "member_id",
                      "group_number": "group_number",
                      "start_date": "2023-01-15",
                      "end_date": "2023-01-15",
                      "plan_dates": [],
                      "subscriber": {},
                      "dependent": {},
                      "trading_partner": "trading_partner"
                    },
                    "benefits": {
                      "plan_coverage": {},
                      "service_specific_coverage": [],
                      "benefits_related_entities": [
                        {},
                        {}
                      ],
                      "non_covered_details": [],
                      "notes": "notes",
                      "autoUpdatedEligibilityCheckId": "autoUpdatedEligibilityCheckId"
                    },
                    "other_coverages": [
                      {
                        "kind": "MEDICARE_PART_A",
                        "payer_order": "PRIMARY",
                        "insurance_type_code": "insurance_type_code",
                        "entity_name": "entity_name",
                        "entity_role": "entity_role",
                        "entity_identification": "entity_identification",
                        "entity_identification_value": "entity_identification_value",
                        "service_type_codes": [],
                        "policy_number": "policy_number",
                        "member_id": "member_id",
                        "start_date": "2023-01-15",
                        "end_date": "2023-01-15",
                        "notes": []
                      },
                      {
                        "kind": "MEDICARE_PART_A",
                        "payer_order": "PRIMARY",
                        "insurance_type_code": "insurance_type_code",
                        "entity_name": "entity_name",
                        "entity_role": "entity_role",
                        "entity_identification": "entity_identification",
                        "entity_identification_value": "entity_identification_value",
                        "service_type_codes": [],
                        "policy_number": "policy_number",
                        "member_id": "member_id",
                        "start_date": "2023-01-15",
                        "end_date": "2023-01-15",
                        "notes": []
                      }
                    ],
                    "medicaid_fields": {
                      "eligibility_category": {
                        "category": "SSI",
                        "raw_text": "raw_text",
                        "source": "PLAN_INFORMATION"
                      },
                      "is_expansion_adult": true,
                      "is_dual_eligible": true,
                      "is_qmb": true,
                      "renewal_date": "2023-01-15",
                      "renewal_date_source": "NOTE"
                    },
                    "medicare_id": {
                      "value": "value",
                      "source": "PLAN_INFORMATION_HIC_NUMBER"
                    },
                    "plan_type": "STATE_MEDICAID"
                  }
                ],
                "coverages_found": 1,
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
                ]
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/coverages/v1/insurance-discovery/check_id")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.PreEncounter.Coverages.V1.GetInsuranceDiscoveryAsync(
            "check_id"
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
