using global::Candid.Net.PreEncounter.EligibilityChecks.V1;
using global::Candid.Net.Test.Unit.MockServer;
using global::Candid.Net.Test.Utils;
using NUnit.Framework;

namespace Candid.Net.Test.Unit.MockServer.PreEncounter.EligibilityChecks.V1;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class PollBatchTest : BaseMockServerTest
{
    [global::NUnit.Framework.Test]
    public async global::System.Threading.Tasks.Task MockServerTest()
    {
        const string mockResponse = """
            {
              "items": [
                {
                  "batch_id": "batch_id",
                  "errors": [
                    {
                      "source": "CANDID",
                      "errorDetails": {
                        "field?": "field?",
                        "description?": "description?",
                        "location?": "location?",
                        "possibleResolutions?": "possibleResolutions?",
                        "code?": "code?",
                        "followupAction?": "followupAction?"
                      }
                    },
                    {
                      "source": "CANDID",
                      "errorDetails": {
                        "field?": "field?",
                        "description?": "description?",
                        "location?": "location?",
                        "possibleResolutions?": "possibleResolutions?",
                        "code?": "code?",
                        "followupAction?": "followupAction?"
                      }
                    }
                  ],
                  "request": {
                    "submitter_transaction_identifier": "submitter_transaction_identifier",
                    "payer_id": "payer_id",
                    "provider": {
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "npi": "npi"
                    },
                    "subscriber": {
                      "member_id": "member_id",
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "date_of_birth": "2023-01-15"
                    },
                    "dependent": {
                      "member_id": "member_id",
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "date_of_birth": "2023-01-15"
                    },
                    "encounter": {
                      "date_of_service": "2023-01-15",
                      "service_type_codes": [
                        "service_type_codes",
                        "service_type_codes"
                      ]
                    },
                    "get_existing_check_initiated_after": "2024-01-15T09:30:00.000Z",
                    "source": "source",
                    "portal_password": "portal_password",
                    "portal_username": "portal_username"
                  },
                  "response": {
                    "key": "value"
                  },
                  "parsed_response": {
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
                      "plan_dates": [
                        {
                          "start_date": "2023-01-15",
                          "field_name": "field_name"
                        },
                        {
                          "start_date": "2023-01-15",
                          "field_name": "field_name"
                        }
                      ],
                      "subscriber": {
                        "member_id": "member_id",
                        "group_number": "group_number",
                        "first_name": "first_name",
                        "middle_name": "middle_name",
                        "last_name": "last_name",
                        "date_of_birth": "date_of_birth",
                        "gender": "gender",
                        "address": {}
                      },
                      "dependent": {
                        "member_id": "member_id",
                        "group_number": "group_number",
                        "first_name": "first_name",
                        "middle_name": "middle_name",
                        "last_name": "last_name",
                        "date_of_birth": "date_of_birth",
                        "gender": "gender",
                        "address": {}
                      },
                      "trading_partner": "trading_partner"
                    },
                    "benefits": {
                      "plan_coverage": {
                        "in_network": {},
                        "in_network_flat": [],
                        "out_of_network": {},
                        "out_of_network_flat": []
                      },
                      "service_specific_coverage": [
                        {
                          "service_code": "1"
                        },
                        {
                          "service_code": "1"
                        }
                      ],
                      "benefits_related_entities": [
                        {},
                        {}
                      ],
                      "non_covered_details": [
                        {
                          "type": "DEDUCTIBLE",
                          "coverageLevel": "EMPLOYEE_AND_CHILDREN",
                          "unit": "PERCENT",
                          "value": 1.1
                        },
                        {
                          "type": "DEDUCTIBLE",
                          "coverageLevel": "EMPLOYEE_AND_CHILDREN",
                          "unit": "PERCENT",
                          "value": 1.1
                        }
                      ],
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
                        "service_type_codes": [
                          "service_type_codes",
                          "service_type_codes"
                        ],
                        "policy_number": "policy_number",
                        "member_id": "member_id",
                        "start_date": "2023-01-15",
                        "end_date": "2023-01-15",
                        "notes": [
                          "notes",
                          "notes"
                        ]
                      },
                      {
                        "kind": "MEDICARE_PART_A",
                        "payer_order": "PRIMARY",
                        "insurance_type_code": "insurance_type_code",
                        "entity_name": "entity_name",
                        "entity_role": "entity_role",
                        "entity_identification": "entity_identification",
                        "entity_identification_value": "entity_identification_value",
                        "service_type_codes": [
                          "service_type_codes",
                          "service_type_codes"
                        ],
                        "policy_number": "policy_number",
                        "member_id": "member_id",
                        "start_date": "2023-01-15",
                        "end_date": "2023-01-15",
                        "notes": [
                          "notes",
                          "notes"
                        ]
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
                  "request_corrections": [
                    {
                      "property": "property",
                      "request_value": "request_value",
                      "corrected_value": "corrected_value"
                    },
                    {
                      "property": "property",
                      "request_value": "request_value",
                      "corrected_value": "corrected_value"
                    }
                  ]
                },
                {
                  "batch_id": "batch_id",
                  "errors": [
                    {
                      "source": "CANDID",
                      "errorDetails": {
                        "field?": "field?",
                        "description?": "description?",
                        "location?": "location?",
                        "possibleResolutions?": "possibleResolutions?",
                        "code?": "code?",
                        "followupAction?": "followupAction?"
                      }
                    },
                    {
                      "source": "CANDID",
                      "errorDetails": {
                        "field?": "field?",
                        "description?": "description?",
                        "location?": "location?",
                        "possibleResolutions?": "possibleResolutions?",
                        "code?": "code?",
                        "followupAction?": "followupAction?"
                      }
                    }
                  ],
                  "request": {
                    "submitter_transaction_identifier": "submitter_transaction_identifier",
                    "payer_id": "payer_id",
                    "provider": {
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "npi": "npi"
                    },
                    "subscriber": {
                      "member_id": "member_id",
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "date_of_birth": "2023-01-15"
                    },
                    "dependent": {
                      "member_id": "member_id",
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "date_of_birth": "2023-01-15"
                    },
                    "encounter": {
                      "date_of_service": "2023-01-15",
                      "service_type_codes": [
                        "service_type_codes",
                        "service_type_codes"
                      ]
                    },
                    "get_existing_check_initiated_after": "2024-01-15T09:30:00.000Z",
                    "source": "source",
                    "portal_password": "portal_password",
                    "portal_username": "portal_username"
                  },
                  "response": {
                    "key": "value"
                  },
                  "parsed_response": {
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
                      "plan_dates": [
                        {
                          "start_date": "2023-01-15",
                          "field_name": "field_name"
                        },
                        {
                          "start_date": "2023-01-15",
                          "field_name": "field_name"
                        }
                      ],
                      "subscriber": {
                        "member_id": "member_id",
                        "group_number": "group_number",
                        "first_name": "first_name",
                        "middle_name": "middle_name",
                        "last_name": "last_name",
                        "date_of_birth": "date_of_birth",
                        "gender": "gender",
                        "address": {}
                      },
                      "dependent": {
                        "member_id": "member_id",
                        "group_number": "group_number",
                        "first_name": "first_name",
                        "middle_name": "middle_name",
                        "last_name": "last_name",
                        "date_of_birth": "date_of_birth",
                        "gender": "gender",
                        "address": {}
                      },
                      "trading_partner": "trading_partner"
                    },
                    "benefits": {
                      "plan_coverage": {
                        "in_network": {},
                        "in_network_flat": [],
                        "out_of_network": {},
                        "out_of_network_flat": []
                      },
                      "service_specific_coverage": [
                        {
                          "service_code": "1"
                        },
                        {
                          "service_code": "1"
                        }
                      ],
                      "benefits_related_entities": [
                        {},
                        {}
                      ],
                      "non_covered_details": [
                        {
                          "type": "DEDUCTIBLE",
                          "coverageLevel": "EMPLOYEE_AND_CHILDREN",
                          "unit": "PERCENT",
                          "value": 1.1
                        },
                        {
                          "type": "DEDUCTIBLE",
                          "coverageLevel": "EMPLOYEE_AND_CHILDREN",
                          "unit": "PERCENT",
                          "value": 1.1
                        }
                      ],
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
                        "service_type_codes": [
                          "service_type_codes",
                          "service_type_codes"
                        ],
                        "policy_number": "policy_number",
                        "member_id": "member_id",
                        "start_date": "2023-01-15",
                        "end_date": "2023-01-15",
                        "notes": [
                          "notes",
                          "notes"
                        ]
                      },
                      {
                        "kind": "MEDICARE_PART_A",
                        "payer_order": "PRIMARY",
                        "insurance_type_code": "insurance_type_code",
                        "entity_name": "entity_name",
                        "entity_role": "entity_role",
                        "entity_identification": "entity_identification",
                        "entity_identification_value": "entity_identification_value",
                        "service_type_codes": [
                          "service_type_codes",
                          "service_type_codes"
                        ],
                        "policy_number": "policy_number",
                        "member_id": "member_id",
                        "start_date": "2023-01-15",
                        "end_date": "2023-01-15",
                        "notes": [
                          "notes",
                          "notes"
                        ]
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
                  "request_corrections": [
                    {
                      "property": "property",
                      "request_value": "request_value",
                      "corrected_value": "corrected_value"
                    },
                    {
                      "property": "property",
                      "request_value": "request_value",
                      "corrected_value": "corrected_value"
                    }
                  ]
                }
              ],
              "next_page_token": "next_page_token",
              "prev_page_token": "prev_page_token",
              "total": 1
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/eligibility-checks/v1/batch/batch_id")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.PreEncounter.EligibilityChecks.V1.PollBatchAsync(
            "batch_id",
            new BatchEligibilityPollRequest()
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
