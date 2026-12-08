using global::Candid.Net.ChargeEntry.V1;
using global::Candid.Net.CustomSchemas.V1;
using global::Candid.Net.Test.Unit.MockServer;
using global::Candid.Net.Test.Utils;
using NUnit.Framework;

namespace Candid.Net.Test.Unit.MockServer.ChargeEntry.V1;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class FindByMetadataTest : BaseMockServerTest
{
    [global::NUnit.Framework.Test]
    public async global::System.Threading.Tasks.Task MockServerTest()
    {
        const string requestJson = """
            {
              "metadata": [
                {
                  "schema_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                  "content": {
                    "content": {
                      "key": "value"
                    }
                  }
                },
                {
                  "schema_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                  "content": {
                    "content": {
                      "key": "value"
                    }
                  }
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "items": [
                {
                  "id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                  "status": "planned",
                  "data": {
                    "patient": {
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "gender": "male",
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
                      },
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
                      "non_insurance_payers_info": [
                        {
                          "non_insurance_payer_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                          "member_id": "member_id",
                          "clinical_trial_info": []
                        },
                        {
                          "non_insurance_payer_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                          "member_id": "member_id",
                          "clinical_trial_info": []
                        }
                      ]
                    },
                    "tag_names": [
                      "tag_names",
                      "tag_names"
                    ],
                    "pay_to_address": {
                      "zip_plus_four_code": "zip_plus_four_code",
                      "address1": "address1",
                      "address2": "address2",
                      "city": "city",
                      "state": "AA",
                      "country": "country",
                      "administrative_area": "administrative_area",
                      "zip_code": "zip_code"
                    },
                    "vitals": {
                      "height_in": 1,
                      "weight_lbs": 1,
                      "blood_pressure_systolic_mmhg": 1,
                      "blood_pressure_diastolic_mmhg": 1,
                      "body_temperature_f": 1.1,
                      "hemoglobin_gdl": 1.1,
                      "hematocrit_pct": 1.1
                    },
                    "clinical_notes": [
                      {
                        "category": "clinical",
                        "notes": [
                          {},
                          {}
                        ]
                      },
                      {
                        "category": "clinical",
                        "notes": [
                          {},
                          {}
                        ]
                      }
                    ],
                    "claim_supplemental_information": [
                      {
                        "attachment_report_type_code": "03",
                        "attachment_transmission_code": "AA",
                        "attachment_control_number": "attachment_control_number"
                      },
                      {
                        "attachment_report_type_code": "03",
                        "attachment_transmission_code": "AA",
                        "attachment_control_number": "attachment_control_number"
                      }
                    ],
                    "epsdt_referral": {
                      "condition_indicator1": "AV",
                      "condition_indicator2": "AV",
                      "condition_indicator3": "AV"
                    },
                    "existing_medications": [
                      {
                        "name": "name",
                        "rx_cui": "rx_cui",
                        "dosage": "dosage",
                        "dosage_form": "dosage_form",
                        "frequency": "frequency",
                        "as_needed": true
                      },
                      {
                        "name": "name",
                        "rx_cui": "rx_cui",
                        "dosage": "dosage",
                        "dosage_form": "dosage_form",
                        "frequency": "frequency",
                        "as_needed": true
                      }
                    ],
                    "guarantor": {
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
                      },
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
                      "auto_charge_consent": true
                    },
                    "subscriber_primary": {
                      "insurance_card": {
                        "group_number": "group_number",
                        "plan_name": "plan_name",
                        "plan_type": "09",
                        "insurance_type": "01",
                        "payer_plan_group_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                        "payer_address": {},
                        "member_id": "member_id",
                        "payer_name": "payer_name",
                        "payer_id": "payer_id",
                        "rx_bin": "rx_bin",
                        "rx_pcn": "rx_pcn",
                        "image_url_front": "image_url_front",
                        "image_url_back": "image_url_back",
                        "emr_payer_crosswalk": "HEALTHIE",
                        "payer_plan_group_name": "payer_plan_group_name"
                      },
                      "patient_relationship_to_subscriber_code": "01",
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
                      },
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "gender": "male"
                    },
                    "subscriber_secondary": {
                      "insurance_card": {
                        "group_number": "group_number",
                        "plan_name": "plan_name",
                        "plan_type": "09",
                        "insurance_type": "01",
                        "payer_plan_group_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                        "payer_address": {},
                        "member_id": "member_id",
                        "payer_name": "payer_name",
                        "payer_id": "payer_id",
                        "rx_bin": "rx_bin",
                        "rx_pcn": "rx_pcn",
                        "image_url_front": "image_url_front",
                        "image_url_back": "image_url_back",
                        "emr_payer_crosswalk": "HEALTHIE",
                        "payer_plan_group_name": "payer_plan_group_name"
                      },
                      "patient_relationship_to_subscriber_code": "01",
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
                      },
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "gender": "male"
                    },
                    "subscriber_tertiary": {
                      "insurance_card": {
                        "group_number": "group_number",
                        "plan_name": "plan_name",
                        "plan_type": "09",
                        "insurance_type": "01",
                        "payer_plan_group_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                        "payer_address": {},
                        "member_id": "member_id",
                        "payer_name": "payer_name",
                        "payer_id": "payer_id",
                        "rx_bin": "rx_bin",
                        "rx_pcn": "rx_pcn",
                        "image_url_front": "image_url_front",
                        "image_url_back": "image_url_back",
                        "emr_payer_crosswalk": "HEALTHIE",
                        "payer_plan_group_name": "payer_plan_group_name"
                      },
                      "patient_relationship_to_subscriber_code": "01",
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
                      },
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "gender": "male"
                    },
                    "interventions": [
                      {
                        "name": "name",
                        "category": "allopathic",
                        "description": "description",
                        "medication": {
                          "name": "name",
                          "rx_cui": "rx_cui",
                          "dosage": "dosage",
                          "dosage_form": "dosage_form",
                          "frequency": "frequency",
                          "as_needed": true
                        },
                        "labs": [
                          {},
                          {}
                        ]
                      },
                      {
                        "name": "name",
                        "category": "allopathic",
                        "description": "description",
                        "medication": {
                          "name": "name",
                          "rx_cui": "rx_cui",
                          "dosage": "dosage",
                          "dosage_form": "dosage_form",
                          "frequency": "frequency",
                          "as_needed": true
                        },
                        "labs": [
                          {},
                          {}
                        ]
                      }
                    ],
                    "schema_instances": [
                      {
                        "schema_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                        "content": {
                          "content": {
                            "key": "value"
                          }
                        }
                      },
                      {
                        "schema_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                        "content": {
                          "content": {
                            "key": "value"
                          }
                        }
                      }
                    ],
                    "external_claim_submission": {
                      "claim_created_at": "2024-01-15T09:30:00.000Z",
                      "patient_control_number": "patient_control_number",
                      "submission_records": [
                        {
                          "submitted_at": "2024-01-15T09:30:00.000Z",
                          "claim_frequency_code": "0",
                          "payer_responsibility": "primary",
                          "intended_submission_medium": "paper"
                        },
                        {
                          "submitted_at": "2024-01-15T09:30:00.000Z",
                          "claim_frequency_code": "0",
                          "payer_responsibility": "primary",
                          "intended_submission_medium": "paper"
                        }
                      ]
                    },
                    "service_lines": [
                      {
                        "modifiers": [
                          "AV",
                          "AV"
                        ],
                        "has_epsdt_indicator": true,
                        "has_family_planning_indicator": true,
                        "has_emergency_indicator": true,
                        "procedure_code": "procedure_code",
                        "quantity": "quantity",
                        "units": "MJ",
                        "charge_amount_cents": 1,
                        "diagnosis_pointers": [
                          1,
                          1
                        ],
                        "drug_identification": {
                          "service_id_qualifier": "EN",
                          "national_drug_code": "national_drug_code",
                          "national_drug_unit_count": "national_drug_unit_count",
                          "measurement_unit_code": "ML",
                          "link_sequence_number": "link_sequence_number",
                          "pharmacy_prescription_number": "pharmacy_prescription_number",
                          "conversion_formula": "conversion_formula",
                          "drug_description": "drug_description"
                        },
                        "place_of_service_code": "01",
                        "description": "description",
                        "date_of_service": "2023-01-15",
                        "end_date_of_service": "2023-01-15",
                        "ordering_provider": {
                          "npi": "npi",
                          "taxonomy_code": "taxonomy_code",
                          "address": {},
                          "first_name": "first_name",
                          "last_name": "last_name",
                          "organization_name": "organization_name"
                        },
                        "rendering_provider": {
                          "npi": "npi",
                          "taxonomy_code": "taxonomy_code",
                          "address": {},
                          "secondary_identification": {},
                          "first_name": "first_name",
                          "last_name": "last_name",
                          "organization_name": "organization_name"
                        },
                        "test_results": [
                          {},
                          {}
                        ],
                        "note": "note",
                        "revenue_code": "revenue_code",
                        "prior_authorization_number": "prior_authorization_number",
                        "external_id": "external_id"
                      },
                      {
                        "modifiers": [
                          "AV",
                          "AV"
                        ],
                        "has_epsdt_indicator": true,
                        "has_family_planning_indicator": true,
                        "has_emergency_indicator": true,
                        "procedure_code": "procedure_code",
                        "quantity": "quantity",
                        "units": "MJ",
                        "charge_amount_cents": 1,
                        "diagnosis_pointers": [
                          1,
                          1
                        ],
                        "drug_identification": {
                          "service_id_qualifier": "EN",
                          "national_drug_code": "national_drug_code",
                          "national_drug_unit_count": "national_drug_unit_count",
                          "measurement_unit_code": "ML",
                          "link_sequence_number": "link_sequence_number",
                          "pharmacy_prescription_number": "pharmacy_prescription_number",
                          "conversion_formula": "conversion_formula",
                          "drug_description": "drug_description"
                        },
                        "place_of_service_code": "01",
                        "description": "description",
                        "date_of_service": "2023-01-15",
                        "end_date_of_service": "2023-01-15",
                        "ordering_provider": {
                          "npi": "npi",
                          "taxonomy_code": "taxonomy_code",
                          "address": {},
                          "first_name": "first_name",
                          "last_name": "last_name",
                          "organization_name": "organization_name"
                        },
                        "rendering_provider": {
                          "npi": "npi",
                          "taxonomy_code": "taxonomy_code",
                          "address": {},
                          "secondary_identification": {},
                          "first_name": "first_name",
                          "last_name": "last_name",
                          "organization_name": "organization_name"
                        },
                        "test_results": [
                          {},
                          {}
                        ],
                        "note": "note",
                        "revenue_code": "revenue_code",
                        "prior_authorization_number": "prior_authorization_number",
                        "external_id": "external_id"
                      }
                    ],
                    "patient_histories": [
                      {
                        "category": "present_illness",
                        "questions": [
                          {},
                          {}
                        ]
                      },
                      {
                        "category": "present_illness",
                        "questions": [
                          {},
                          {}
                        ]
                      }
                    ],
                    "billing_notes": [
                      {
                        "text": "text"
                      },
                      {
                        "text": "text"
                      }
                    ],
                    "service_facility": {
                      "organization_name": "organization_name",
                      "npi": "npi",
                      "address": {
                        "zip_plus_four_code": "zip_plus_four_code",
                        "address1": "address1",
                        "address2": "address2",
                        "city": "city",
                        "state": "AA",
                        "country": "country",
                        "administrative_area": "administrative_area",
                        "zip_code": "zip_code"
                      },
                      "secondary_identification": "secondary_identification",
                      "mammography_certification_number": "mammography_certification_number"
                    },
                    "service_facility_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                    "rendering_provider": {
                      "npi": "npi",
                      "taxonomy_code": "taxonomy_code",
                      "address": {
                        "zip_plus_four_code": "zip_plus_four_code",
                        "address1": "address1",
                        "address2": "address2",
                        "city": "city",
                        "state": "AA",
                        "country": "country",
                        "administrative_area": "administrative_area",
                        "zip_code": "zip_code"
                      },
                      "secondary_identification": {
                        "reference_identification": "reference_identification",
                        "reference_identification_qualifier": "0B"
                      },
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "organization_name": "organization_name"
                    },
                    "referring_provider": {
                      "npi": "npi",
                      "taxonomy_code": "taxonomy_code",
                      "address": {
                        "zip_plus_four_code": "zip_plus_four_code",
                        "address1": "address1",
                        "address2": "address2",
                        "city": "city",
                        "state": "AA",
                        "country": "country",
                        "administrative_area": "administrative_area",
                        "zip_code": "zip_code"
                      },
                      "qualifier": "DQ",
                      "secondary_identification": {
                        "reference_identification": "reference_identification",
                        "reference_identification_qualifier": "0B"
                      },
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "organization_name": "organization_name"
                    },
                    "initial_referring_provider": {
                      "npi": "npi",
                      "taxonomy_code": "taxonomy_code",
                      "address": {
                        "zip_plus_four_code": "zip_plus_four_code",
                        "address1": "address1",
                        "address2": "address2",
                        "city": "city",
                        "state": "AA",
                        "country": "country",
                        "administrative_area": "administrative_area",
                        "zip_code": "zip_code"
                      },
                      "qualifier": "DQ",
                      "secondary_identification": {
                        "reference_identification": "reference_identification",
                        "reference_identification_qualifier": "0B"
                      },
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "organization_name": "organization_name"
                    },
                    "supervising_provider": {
                      "npi": "npi",
                      "taxonomy_code": "taxonomy_code",
                      "address": {
                        "zip_plus_four_code": "zip_plus_four_code",
                        "address1": "address1",
                        "address2": "address2",
                        "city": "city",
                        "state": "AA",
                        "country": "country",
                        "administrative_area": "administrative_area",
                        "zip_code": "zip_code"
                      },
                      "secondary_identification": {
                        "reference_identification": "reference_identification",
                        "reference_identification_qualifier": "0B"
                      },
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "organization_name": "organization_name"
                    },
                    "treating_provider": {
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "npi": "npi",
                      "taxonomy_code": "taxonomy_code",
                      "address": {
                        "zip_plus_four_code": "zip_plus_four_code",
                        "address1": "address1",
                        "address2": "address2",
                        "city": "city",
                        "state": "AA",
                        "country": "country",
                        "administrative_area": "administrative_area",
                        "zip_code": "zip_code"
                      },
                      "license_type": "MD"
                    },
                    "billing_provider": {
                      "address": {
                        "zip_plus_four_code": "zip_plus_four_code",
                        "address1": "address1",
                        "address2": "address2",
                        "city": "city",
                        "state": "AA",
                        "country": "country",
                        "administrative_area": "administrative_area",
                        "zip_code": "zip_code"
                      },
                      "tax_id": "tax_id",
                      "npi": "npi",
                      "taxonomy_code": "taxonomy_code",
                      "provider_commercial_license_type": "0",
                      "secondary_identification": {
                        "reference_identification": "reference_identification",
                        "reference_identification_qualifier": "G2"
                      },
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "organization_name": "organization_name"
                    },
                    "related_causes_information": {
                      "related_causes_code_1": "AA",
                      "related_causes_code_2": "AA",
                      "state_or_province_code": "state_or_province_code"
                    },
                    "property_casualty_claim_number": "property_casualty_claim_number",
                    "accident_date": "2023-01-15",
                    "initial_treatment_date": "2023-01-15",
                    "property_casualty_patient_identifier": {
                      "property_casualty_patient_identifier_qualifier": "1W",
                      "property_casualty_patient_identifier": "property_casualty_patient_identifier"
                    },
                    "health_care_code_information": {
                      "principal_diagnosis": {
                        "principal_diagnosis_code_qualifier": "BK",
                        "primary_diagnosis_code": "primary_diagnosis_code",
                        "present_on_admission_indicator": "Y"
                      },
                      "other_diagnosis_information": [
                        {
                          "other_diagnosis_code_qualifier": "BF",
                          "other_diagnosis": "other_diagnosis",
                          "present_on_admission_indicator": "Y"
                        },
                        {
                          "other_diagnosis_code_qualifier": "BF",
                          "other_diagnosis": "other_diagnosis",
                          "present_on_admission_indicator": "Y"
                        }
                      ],
                      "admitting_diagnosis": {
                        "admitting_diagnosis_code_qualifier": "BJ",
                        "admitting_diagnosis_code": "admitting_diagnosis_code"
                      },
                      "patient_reasons_for_visit": [
                        {
                          "patient_reason_for_visit_code_qualifier": "PR",
                          "patient_reason_for_visit": "patient_reason_for_visit"
                        },
                        {
                          "patient_reason_for_visit_code_qualifier": "PR",
                          "patient_reason_for_visit": "patient_reason_for_visit"
                        }
                      ],
                      "external_causes_of_injury": [
                        {
                          "external_cause_of_injury_code_qualifier": "BN",
                          "external_cause_of_injury_code": "external_cause_of_injury_code",
                          "present_on_admission_indicator": "Y"
                        },
                        {
                          "external_cause_of_injury_code_qualifier": "BN",
                          "external_cause_of_injury_code": "external_cause_of_injury_code",
                          "present_on_admission_indicator": "Y"
                        }
                      ],
                      "diagnosis_related_groups": {
                        "diagnosis_related_group_code_qualifier": "DR",
                        "diagnosis_related_group_code": "diagnosis_related_group_code"
                      },
                      "principal_procedure": {
                        "principal_procedure_code_qualifier": "BBR",
                        "principal_procedure_code": "principal_procedure_code",
                        "procedure_date": "2023-01-15"
                      },
                      "other_procedure_information": [
                        {
                          "other_procedure_code_qualifier": "BBQ",
                          "other_procedure_code": "other_procedure_code",
                          "other_procedure_date": "2023-01-15"
                        },
                        {
                          "other_procedure_code_qualifier": "BBQ",
                          "other_procedure_code": "other_procedure_code",
                          "other_procedure_date": "2023-01-15"
                        }
                      ],
                      "occurrence_span_information": [
                        {
                          "occurrence_span_code_qualifier": "BI",
                          "occurrence_span_code": "occurrence_span_code",
                          "occurrence_span_date": {}
                        },
                        {
                          "occurrence_span_code_qualifier": "BI",
                          "occurrence_span_code": "occurrence_span_code",
                          "occurrence_span_date": {}
                        }
                      ],
                      "occurrence_information": [
                        {
                          "occurrence_code_qualifier": "BH",
                          "occurrence_code": "occurrence_code",
                          "occurrence_date": "2023-01-15"
                        },
                        {
                          "occurrence_code_qualifier": "BH",
                          "occurrence_code": "occurrence_code",
                          "occurrence_date": "2023-01-15"
                        }
                      ],
                      "treatment_code_information": [
                        {
                          "treatment_code_qualifier": "TC",
                          "treatment_code": "treatment_code"
                        },
                        {
                          "treatment_code_qualifier": "TC",
                          "treatment_code": "treatment_code"
                        }
                      ],
                      "value_information": [
                        {
                          "value_code_qualifier": "BE",
                          "value_code": "value_code",
                          "value_code_amount": "value_code_amount"
                        },
                        {
                          "value_code_qualifier": "BE",
                          "value_code": "value_code",
                          "value_code_amount": "value_code_amount"
                        }
                      ],
                      "condition_information": [
                        {
                          "condition_code_qualifier": "BG",
                          "condition_code": "condition_code"
                        },
                        {
                          "condition_code_qualifier": "BG",
                          "condition_code": "condition_code"
                        }
                      ]
                    },
                    "attending_provider": {
                      "npi": "npi",
                      "taxonomy_code": "taxonomy_code",
                      "address": {
                        "zip_plus_four_code": "zip_plus_four_code",
                        "address1": "address1",
                        "address2": "address2",
                        "city": "city",
                        "state": "AA",
                        "country": "country",
                        "administrative_area": "administrative_area",
                        "zip_code": "zip_code"
                      },
                      "secondary_identification": {
                        "reference_identification": "reference_identification",
                        "reference_identification_qualifier": "0B"
                      },
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "organization_name": "organization_name"
                    },
                    "admission_hour": 1,
                    "admission_type_code": "1",
                    "admission_source_code": "1",
                    "discharge_hour": 1,
                    "discharge_status": "01",
                    "operating_provider": {
                      "npi": "npi",
                      "taxonomy_code": "taxonomy_code",
                      "address": {
                        "zip_plus_four_code": "zip_plus_four_code",
                        "address1": "address1",
                        "address2": "address2",
                        "city": "city",
                        "state": "AA",
                        "country": "country",
                        "administrative_area": "administrative_area",
                        "zip_code": "zip_code"
                      },
                      "secondary_identification": {
                        "reference_identification": "reference_identification",
                        "reference_identification_qualifier": "0B"
                      },
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "organization_name": "organization_name"
                    },
                    "other_operating_provider": {
                      "npi": "npi",
                      "taxonomy_code": "taxonomy_code",
                      "address": {
                        "zip_plus_four_code": "zip_plus_four_code",
                        "address1": "address1",
                        "address2": "address2",
                        "city": "city",
                        "state": "AA",
                        "country": "country",
                        "administrative_area": "administrative_area",
                        "zip_code": "zip_code"
                      },
                      "secondary_identification": {
                        "reference_identification": "reference_identification",
                        "reference_identification_qualifier": "0B"
                      },
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "organization_name": "organization_name"
                    },
                    "type_of_bill": {
                      "raw_code": "raw_code",
                      "type_of_facility": "1",
                      "type_of_care": "1",
                      "frequency_code": "0"
                    },
                    "accident_state_or_province_code": "AA",
                    "benefits_assigned_to_provider": true,
                    "prior_authorization_number": "prior_authorization_number",
                    "external_id": "external_id",
                    "date_of_service": "2023-01-15",
                    "billable_status": "BILLABLE",
                    "responsible_party": "INSURANCE_PAY",
                    "provider_accepts_assignment": true,
                    "synchronicity": "Synchronous",
                    "place_of_service_code": "01",
                    "appointment_type": "appointment_type",
                    "end_date_of_service": "2023-01-15",
                    "additional_information": "additional_information",
                    "outside_lab": true,
                    "outside_lab_charges_amount_cents": 1,
                    "purchased_service_provider_npi": "purchased_service_provider_npi",
                    "service_authorization_exception_code": "1",
                    "admission_date": "2023-01-15",
                    "discharge_date": "2023-01-15",
                    "onset_of_current_illness_or_symptom_date": "2023-01-15",
                    "last_menstrual_period_date": "2023-01-15",
                    "delay_reason_code": "1",
                    "patient_authorized_release": true,
                    "referral_number": "referral_number",
                    "secondary_payer_carrier_code": "secondary_payer_carrier_code"
                  },
                  "submission_expectation": "TARGET_PROFESSIONAL",
                  "date_of_service": "2023-01-15",
                  "patient_external_id": "patient_external_id",
                  "charge_external_id": "charge_external_id",
                  "ehr_source_url": "ehr_source_url",
                  "originating_system": "originating_system",
                  "claim_creation_category": "claim_creation_category",
                  "metadata": [
                    {
                      "schema_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                      "content": {
                        "content": {
                          "key": "value"
                        }
                      }
                    },
                    {
                      "schema_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                      "content": {
                        "content": {
                          "key": "value"
                        }
                      }
                    }
                  ],
                  "updates": [
                    {
                      "id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                      "message": "message",
                      "resolved": true
                    },
                    {
                      "id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                      "message": "message",
                      "resolved": true
                    }
                  ]
                },
                {
                  "id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                  "status": "planned",
                  "data": {
                    "patient": {
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "gender": "male",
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
                      },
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
                      "non_insurance_payers_info": [
                        {
                          "non_insurance_payer_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                          "member_id": "member_id",
                          "clinical_trial_info": []
                        },
                        {
                          "non_insurance_payer_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                          "member_id": "member_id",
                          "clinical_trial_info": []
                        }
                      ]
                    },
                    "tag_names": [
                      "tag_names",
                      "tag_names"
                    ],
                    "pay_to_address": {
                      "zip_plus_four_code": "zip_plus_four_code",
                      "address1": "address1",
                      "address2": "address2",
                      "city": "city",
                      "state": "AA",
                      "country": "country",
                      "administrative_area": "administrative_area",
                      "zip_code": "zip_code"
                    },
                    "vitals": {
                      "height_in": 1,
                      "weight_lbs": 1,
                      "blood_pressure_systolic_mmhg": 1,
                      "blood_pressure_diastolic_mmhg": 1,
                      "body_temperature_f": 1.1,
                      "hemoglobin_gdl": 1.1,
                      "hematocrit_pct": 1.1
                    },
                    "clinical_notes": [
                      {
                        "category": "clinical",
                        "notes": [
                          {},
                          {}
                        ]
                      },
                      {
                        "category": "clinical",
                        "notes": [
                          {},
                          {}
                        ]
                      }
                    ],
                    "claim_supplemental_information": [
                      {
                        "attachment_report_type_code": "03",
                        "attachment_transmission_code": "AA",
                        "attachment_control_number": "attachment_control_number"
                      },
                      {
                        "attachment_report_type_code": "03",
                        "attachment_transmission_code": "AA",
                        "attachment_control_number": "attachment_control_number"
                      }
                    ],
                    "epsdt_referral": {
                      "condition_indicator1": "AV",
                      "condition_indicator2": "AV",
                      "condition_indicator3": "AV"
                    },
                    "existing_medications": [
                      {
                        "name": "name",
                        "rx_cui": "rx_cui",
                        "dosage": "dosage",
                        "dosage_form": "dosage_form",
                        "frequency": "frequency",
                        "as_needed": true
                      },
                      {
                        "name": "name",
                        "rx_cui": "rx_cui",
                        "dosage": "dosage",
                        "dosage_form": "dosage_form",
                        "frequency": "frequency",
                        "as_needed": true
                      }
                    ],
                    "guarantor": {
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
                      },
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
                      "auto_charge_consent": true
                    },
                    "subscriber_primary": {
                      "insurance_card": {
                        "group_number": "group_number",
                        "plan_name": "plan_name",
                        "plan_type": "09",
                        "insurance_type": "01",
                        "payer_plan_group_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                        "payer_address": {},
                        "member_id": "member_id",
                        "payer_name": "payer_name",
                        "payer_id": "payer_id",
                        "rx_bin": "rx_bin",
                        "rx_pcn": "rx_pcn",
                        "image_url_front": "image_url_front",
                        "image_url_back": "image_url_back",
                        "emr_payer_crosswalk": "HEALTHIE",
                        "payer_plan_group_name": "payer_plan_group_name"
                      },
                      "patient_relationship_to_subscriber_code": "01",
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
                      },
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "gender": "male"
                    },
                    "subscriber_secondary": {
                      "insurance_card": {
                        "group_number": "group_number",
                        "plan_name": "plan_name",
                        "plan_type": "09",
                        "insurance_type": "01",
                        "payer_plan_group_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                        "payer_address": {},
                        "member_id": "member_id",
                        "payer_name": "payer_name",
                        "payer_id": "payer_id",
                        "rx_bin": "rx_bin",
                        "rx_pcn": "rx_pcn",
                        "image_url_front": "image_url_front",
                        "image_url_back": "image_url_back",
                        "emr_payer_crosswalk": "HEALTHIE",
                        "payer_plan_group_name": "payer_plan_group_name"
                      },
                      "patient_relationship_to_subscriber_code": "01",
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
                      },
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "gender": "male"
                    },
                    "subscriber_tertiary": {
                      "insurance_card": {
                        "group_number": "group_number",
                        "plan_name": "plan_name",
                        "plan_type": "09",
                        "insurance_type": "01",
                        "payer_plan_group_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                        "payer_address": {},
                        "member_id": "member_id",
                        "payer_name": "payer_name",
                        "payer_id": "payer_id",
                        "rx_bin": "rx_bin",
                        "rx_pcn": "rx_pcn",
                        "image_url_front": "image_url_front",
                        "image_url_back": "image_url_back",
                        "emr_payer_crosswalk": "HEALTHIE",
                        "payer_plan_group_name": "payer_plan_group_name"
                      },
                      "patient_relationship_to_subscriber_code": "01",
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
                      },
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "gender": "male"
                    },
                    "interventions": [
                      {
                        "name": "name",
                        "category": "allopathic",
                        "description": "description",
                        "medication": {
                          "name": "name",
                          "rx_cui": "rx_cui",
                          "dosage": "dosage",
                          "dosage_form": "dosage_form",
                          "frequency": "frequency",
                          "as_needed": true
                        },
                        "labs": [
                          {},
                          {}
                        ]
                      },
                      {
                        "name": "name",
                        "category": "allopathic",
                        "description": "description",
                        "medication": {
                          "name": "name",
                          "rx_cui": "rx_cui",
                          "dosage": "dosage",
                          "dosage_form": "dosage_form",
                          "frequency": "frequency",
                          "as_needed": true
                        },
                        "labs": [
                          {},
                          {}
                        ]
                      }
                    ],
                    "schema_instances": [
                      {
                        "schema_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                        "content": {
                          "content": {
                            "key": "value"
                          }
                        }
                      },
                      {
                        "schema_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                        "content": {
                          "content": {
                            "key": "value"
                          }
                        }
                      }
                    ],
                    "external_claim_submission": {
                      "claim_created_at": "2024-01-15T09:30:00.000Z",
                      "patient_control_number": "patient_control_number",
                      "submission_records": [
                        {
                          "submitted_at": "2024-01-15T09:30:00.000Z",
                          "claim_frequency_code": "0",
                          "payer_responsibility": "primary",
                          "intended_submission_medium": "paper"
                        },
                        {
                          "submitted_at": "2024-01-15T09:30:00.000Z",
                          "claim_frequency_code": "0",
                          "payer_responsibility": "primary",
                          "intended_submission_medium": "paper"
                        }
                      ]
                    },
                    "service_lines": [
                      {
                        "modifiers": [
                          "AV",
                          "AV"
                        ],
                        "has_epsdt_indicator": true,
                        "has_family_planning_indicator": true,
                        "has_emergency_indicator": true,
                        "procedure_code": "procedure_code",
                        "quantity": "quantity",
                        "units": "MJ",
                        "charge_amount_cents": 1,
                        "diagnosis_pointers": [
                          1,
                          1
                        ],
                        "drug_identification": {
                          "service_id_qualifier": "EN",
                          "national_drug_code": "national_drug_code",
                          "national_drug_unit_count": "national_drug_unit_count",
                          "measurement_unit_code": "ML",
                          "link_sequence_number": "link_sequence_number",
                          "pharmacy_prescription_number": "pharmacy_prescription_number",
                          "conversion_formula": "conversion_formula",
                          "drug_description": "drug_description"
                        },
                        "place_of_service_code": "01",
                        "description": "description",
                        "date_of_service": "2023-01-15",
                        "end_date_of_service": "2023-01-15",
                        "ordering_provider": {
                          "npi": "npi",
                          "taxonomy_code": "taxonomy_code",
                          "address": {},
                          "first_name": "first_name",
                          "last_name": "last_name",
                          "organization_name": "organization_name"
                        },
                        "rendering_provider": {
                          "npi": "npi",
                          "taxonomy_code": "taxonomy_code",
                          "address": {},
                          "secondary_identification": {},
                          "first_name": "first_name",
                          "last_name": "last_name",
                          "organization_name": "organization_name"
                        },
                        "test_results": [
                          {},
                          {}
                        ],
                        "note": "note",
                        "revenue_code": "revenue_code",
                        "prior_authorization_number": "prior_authorization_number",
                        "external_id": "external_id"
                      },
                      {
                        "modifiers": [
                          "AV",
                          "AV"
                        ],
                        "has_epsdt_indicator": true,
                        "has_family_planning_indicator": true,
                        "has_emergency_indicator": true,
                        "procedure_code": "procedure_code",
                        "quantity": "quantity",
                        "units": "MJ",
                        "charge_amount_cents": 1,
                        "diagnosis_pointers": [
                          1,
                          1
                        ],
                        "drug_identification": {
                          "service_id_qualifier": "EN",
                          "national_drug_code": "national_drug_code",
                          "national_drug_unit_count": "national_drug_unit_count",
                          "measurement_unit_code": "ML",
                          "link_sequence_number": "link_sequence_number",
                          "pharmacy_prescription_number": "pharmacy_prescription_number",
                          "conversion_formula": "conversion_formula",
                          "drug_description": "drug_description"
                        },
                        "place_of_service_code": "01",
                        "description": "description",
                        "date_of_service": "2023-01-15",
                        "end_date_of_service": "2023-01-15",
                        "ordering_provider": {
                          "npi": "npi",
                          "taxonomy_code": "taxonomy_code",
                          "address": {},
                          "first_name": "first_name",
                          "last_name": "last_name",
                          "organization_name": "organization_name"
                        },
                        "rendering_provider": {
                          "npi": "npi",
                          "taxonomy_code": "taxonomy_code",
                          "address": {},
                          "secondary_identification": {},
                          "first_name": "first_name",
                          "last_name": "last_name",
                          "organization_name": "organization_name"
                        },
                        "test_results": [
                          {},
                          {}
                        ],
                        "note": "note",
                        "revenue_code": "revenue_code",
                        "prior_authorization_number": "prior_authorization_number",
                        "external_id": "external_id"
                      }
                    ],
                    "patient_histories": [
                      {
                        "category": "present_illness",
                        "questions": [
                          {},
                          {}
                        ]
                      },
                      {
                        "category": "present_illness",
                        "questions": [
                          {},
                          {}
                        ]
                      }
                    ],
                    "billing_notes": [
                      {
                        "text": "text"
                      },
                      {
                        "text": "text"
                      }
                    ],
                    "service_facility": {
                      "organization_name": "organization_name",
                      "npi": "npi",
                      "address": {
                        "zip_plus_four_code": "zip_plus_four_code",
                        "address1": "address1",
                        "address2": "address2",
                        "city": "city",
                        "state": "AA",
                        "country": "country",
                        "administrative_area": "administrative_area",
                        "zip_code": "zip_code"
                      },
                      "secondary_identification": "secondary_identification",
                      "mammography_certification_number": "mammography_certification_number"
                    },
                    "service_facility_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                    "rendering_provider": {
                      "npi": "npi",
                      "taxonomy_code": "taxonomy_code",
                      "address": {
                        "zip_plus_four_code": "zip_plus_four_code",
                        "address1": "address1",
                        "address2": "address2",
                        "city": "city",
                        "state": "AA",
                        "country": "country",
                        "administrative_area": "administrative_area",
                        "zip_code": "zip_code"
                      },
                      "secondary_identification": {
                        "reference_identification": "reference_identification",
                        "reference_identification_qualifier": "0B"
                      },
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "organization_name": "organization_name"
                    },
                    "referring_provider": {
                      "npi": "npi",
                      "taxonomy_code": "taxonomy_code",
                      "address": {
                        "zip_plus_four_code": "zip_plus_four_code",
                        "address1": "address1",
                        "address2": "address2",
                        "city": "city",
                        "state": "AA",
                        "country": "country",
                        "administrative_area": "administrative_area",
                        "zip_code": "zip_code"
                      },
                      "qualifier": "DQ",
                      "secondary_identification": {
                        "reference_identification": "reference_identification",
                        "reference_identification_qualifier": "0B"
                      },
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "organization_name": "organization_name"
                    },
                    "initial_referring_provider": {
                      "npi": "npi",
                      "taxonomy_code": "taxonomy_code",
                      "address": {
                        "zip_plus_four_code": "zip_plus_four_code",
                        "address1": "address1",
                        "address2": "address2",
                        "city": "city",
                        "state": "AA",
                        "country": "country",
                        "administrative_area": "administrative_area",
                        "zip_code": "zip_code"
                      },
                      "qualifier": "DQ",
                      "secondary_identification": {
                        "reference_identification": "reference_identification",
                        "reference_identification_qualifier": "0B"
                      },
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "organization_name": "organization_name"
                    },
                    "supervising_provider": {
                      "npi": "npi",
                      "taxonomy_code": "taxonomy_code",
                      "address": {
                        "zip_plus_four_code": "zip_plus_four_code",
                        "address1": "address1",
                        "address2": "address2",
                        "city": "city",
                        "state": "AA",
                        "country": "country",
                        "administrative_area": "administrative_area",
                        "zip_code": "zip_code"
                      },
                      "secondary_identification": {
                        "reference_identification": "reference_identification",
                        "reference_identification_qualifier": "0B"
                      },
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "organization_name": "organization_name"
                    },
                    "treating_provider": {
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "npi": "npi",
                      "taxonomy_code": "taxonomy_code",
                      "address": {
                        "zip_plus_four_code": "zip_plus_four_code",
                        "address1": "address1",
                        "address2": "address2",
                        "city": "city",
                        "state": "AA",
                        "country": "country",
                        "administrative_area": "administrative_area",
                        "zip_code": "zip_code"
                      },
                      "license_type": "MD"
                    },
                    "billing_provider": {
                      "address": {
                        "zip_plus_four_code": "zip_plus_four_code",
                        "address1": "address1",
                        "address2": "address2",
                        "city": "city",
                        "state": "AA",
                        "country": "country",
                        "administrative_area": "administrative_area",
                        "zip_code": "zip_code"
                      },
                      "tax_id": "tax_id",
                      "npi": "npi",
                      "taxonomy_code": "taxonomy_code",
                      "provider_commercial_license_type": "0",
                      "secondary_identification": {
                        "reference_identification": "reference_identification",
                        "reference_identification_qualifier": "G2"
                      },
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "organization_name": "organization_name"
                    },
                    "related_causes_information": {
                      "related_causes_code_1": "AA",
                      "related_causes_code_2": "AA",
                      "state_or_province_code": "state_or_province_code"
                    },
                    "property_casualty_claim_number": "property_casualty_claim_number",
                    "accident_date": "2023-01-15",
                    "initial_treatment_date": "2023-01-15",
                    "property_casualty_patient_identifier": {
                      "property_casualty_patient_identifier_qualifier": "1W",
                      "property_casualty_patient_identifier": "property_casualty_patient_identifier"
                    },
                    "health_care_code_information": {
                      "principal_diagnosis": {
                        "principal_diagnosis_code_qualifier": "BK",
                        "primary_diagnosis_code": "primary_diagnosis_code",
                        "present_on_admission_indicator": "Y"
                      },
                      "other_diagnosis_information": [
                        {
                          "other_diagnosis_code_qualifier": "BF",
                          "other_diagnosis": "other_diagnosis",
                          "present_on_admission_indicator": "Y"
                        },
                        {
                          "other_diagnosis_code_qualifier": "BF",
                          "other_diagnosis": "other_diagnosis",
                          "present_on_admission_indicator": "Y"
                        }
                      ],
                      "admitting_diagnosis": {
                        "admitting_diagnosis_code_qualifier": "BJ",
                        "admitting_diagnosis_code": "admitting_diagnosis_code"
                      },
                      "patient_reasons_for_visit": [
                        {
                          "patient_reason_for_visit_code_qualifier": "PR",
                          "patient_reason_for_visit": "patient_reason_for_visit"
                        },
                        {
                          "patient_reason_for_visit_code_qualifier": "PR",
                          "patient_reason_for_visit": "patient_reason_for_visit"
                        }
                      ],
                      "external_causes_of_injury": [
                        {
                          "external_cause_of_injury_code_qualifier": "BN",
                          "external_cause_of_injury_code": "external_cause_of_injury_code",
                          "present_on_admission_indicator": "Y"
                        },
                        {
                          "external_cause_of_injury_code_qualifier": "BN",
                          "external_cause_of_injury_code": "external_cause_of_injury_code",
                          "present_on_admission_indicator": "Y"
                        }
                      ],
                      "diagnosis_related_groups": {
                        "diagnosis_related_group_code_qualifier": "DR",
                        "diagnosis_related_group_code": "diagnosis_related_group_code"
                      },
                      "principal_procedure": {
                        "principal_procedure_code_qualifier": "BBR",
                        "principal_procedure_code": "principal_procedure_code",
                        "procedure_date": "2023-01-15"
                      },
                      "other_procedure_information": [
                        {
                          "other_procedure_code_qualifier": "BBQ",
                          "other_procedure_code": "other_procedure_code",
                          "other_procedure_date": "2023-01-15"
                        },
                        {
                          "other_procedure_code_qualifier": "BBQ",
                          "other_procedure_code": "other_procedure_code",
                          "other_procedure_date": "2023-01-15"
                        }
                      ],
                      "occurrence_span_information": [
                        {
                          "occurrence_span_code_qualifier": "BI",
                          "occurrence_span_code": "occurrence_span_code",
                          "occurrence_span_date": {}
                        },
                        {
                          "occurrence_span_code_qualifier": "BI",
                          "occurrence_span_code": "occurrence_span_code",
                          "occurrence_span_date": {}
                        }
                      ],
                      "occurrence_information": [
                        {
                          "occurrence_code_qualifier": "BH",
                          "occurrence_code": "occurrence_code",
                          "occurrence_date": "2023-01-15"
                        },
                        {
                          "occurrence_code_qualifier": "BH",
                          "occurrence_code": "occurrence_code",
                          "occurrence_date": "2023-01-15"
                        }
                      ],
                      "treatment_code_information": [
                        {
                          "treatment_code_qualifier": "TC",
                          "treatment_code": "treatment_code"
                        },
                        {
                          "treatment_code_qualifier": "TC",
                          "treatment_code": "treatment_code"
                        }
                      ],
                      "value_information": [
                        {
                          "value_code_qualifier": "BE",
                          "value_code": "value_code",
                          "value_code_amount": "value_code_amount"
                        },
                        {
                          "value_code_qualifier": "BE",
                          "value_code": "value_code",
                          "value_code_amount": "value_code_amount"
                        }
                      ],
                      "condition_information": [
                        {
                          "condition_code_qualifier": "BG",
                          "condition_code": "condition_code"
                        },
                        {
                          "condition_code_qualifier": "BG",
                          "condition_code": "condition_code"
                        }
                      ]
                    },
                    "attending_provider": {
                      "npi": "npi",
                      "taxonomy_code": "taxonomy_code",
                      "address": {
                        "zip_plus_four_code": "zip_plus_four_code",
                        "address1": "address1",
                        "address2": "address2",
                        "city": "city",
                        "state": "AA",
                        "country": "country",
                        "administrative_area": "administrative_area",
                        "zip_code": "zip_code"
                      },
                      "secondary_identification": {
                        "reference_identification": "reference_identification",
                        "reference_identification_qualifier": "0B"
                      },
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "organization_name": "organization_name"
                    },
                    "admission_hour": 1,
                    "admission_type_code": "1",
                    "admission_source_code": "1",
                    "discharge_hour": 1,
                    "discharge_status": "01",
                    "operating_provider": {
                      "npi": "npi",
                      "taxonomy_code": "taxonomy_code",
                      "address": {
                        "zip_plus_four_code": "zip_plus_four_code",
                        "address1": "address1",
                        "address2": "address2",
                        "city": "city",
                        "state": "AA",
                        "country": "country",
                        "administrative_area": "administrative_area",
                        "zip_code": "zip_code"
                      },
                      "secondary_identification": {
                        "reference_identification": "reference_identification",
                        "reference_identification_qualifier": "0B"
                      },
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "organization_name": "organization_name"
                    },
                    "other_operating_provider": {
                      "npi": "npi",
                      "taxonomy_code": "taxonomy_code",
                      "address": {
                        "zip_plus_four_code": "zip_plus_four_code",
                        "address1": "address1",
                        "address2": "address2",
                        "city": "city",
                        "state": "AA",
                        "country": "country",
                        "administrative_area": "administrative_area",
                        "zip_code": "zip_code"
                      },
                      "secondary_identification": {
                        "reference_identification": "reference_identification",
                        "reference_identification_qualifier": "0B"
                      },
                      "first_name": "first_name",
                      "last_name": "last_name",
                      "organization_name": "organization_name"
                    },
                    "type_of_bill": {
                      "raw_code": "raw_code",
                      "type_of_facility": "1",
                      "type_of_care": "1",
                      "frequency_code": "0"
                    },
                    "accident_state_or_province_code": "AA",
                    "benefits_assigned_to_provider": true,
                    "prior_authorization_number": "prior_authorization_number",
                    "external_id": "external_id",
                    "date_of_service": "2023-01-15",
                    "billable_status": "BILLABLE",
                    "responsible_party": "INSURANCE_PAY",
                    "provider_accepts_assignment": true,
                    "synchronicity": "Synchronous",
                    "place_of_service_code": "01",
                    "appointment_type": "appointment_type",
                    "end_date_of_service": "2023-01-15",
                    "additional_information": "additional_information",
                    "outside_lab": true,
                    "outside_lab_charges_amount_cents": 1,
                    "purchased_service_provider_npi": "purchased_service_provider_npi",
                    "service_authorization_exception_code": "1",
                    "admission_date": "2023-01-15",
                    "discharge_date": "2023-01-15",
                    "onset_of_current_illness_or_symptom_date": "2023-01-15",
                    "last_menstrual_period_date": "2023-01-15",
                    "delay_reason_code": "1",
                    "patient_authorized_release": true,
                    "referral_number": "referral_number",
                    "secondary_payer_carrier_code": "secondary_payer_carrier_code"
                  },
                  "submission_expectation": "TARGET_PROFESSIONAL",
                  "date_of_service": "2023-01-15",
                  "patient_external_id": "patient_external_id",
                  "charge_external_id": "charge_external_id",
                  "ehr_source_url": "ehr_source_url",
                  "originating_system": "originating_system",
                  "claim_creation_category": "claim_creation_category",
                  "metadata": [
                    {
                      "schema_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                      "content": {
                        "content": {
                          "key": "value"
                        }
                      }
                    },
                    {
                      "schema_id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                      "content": {
                        "content": {
                          "key": "value"
                        }
                      }
                    }
                  ],
                  "updates": [
                    {
                      "id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                      "message": "message",
                      "resolved": true
                    },
                    {
                      "id": "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                      "message": "message",
                      "resolved": true
                    }
                  ]
                }
              ],
              "item_count": 1,
              "prev_page_token": "prev_page_token",
              "next_page_token": "next_page_token"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/api/charge_entries/v1/find-by-metadata")
                    .UsingPost()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.ChargeEntry.V1.FindByMetadataAsync(
            new FindChargeEntriesByMetadataRequest
            {
                Metadata = new List<SchemaInstance>()
                {
                    new SchemaInstance
                    {
                        SchemaId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                        Content = new Dictionary<string, object?>()
                        {
                            {
                                "content",
                                new Dictionary<object, object?>() { { "key", "value" } }
                            },
                        },
                    },
                    new SchemaInstance
                    {
                        SchemaId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
                        Content = new Dictionary<string, object?>()
                        {
                            {
                                "content",
                                new Dictionary<object, object?>() { { "key", "value" } }
                            },
                        },
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
