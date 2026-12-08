using global::Candid.Net.Core;
using global::Candid.Net.CustomSchemas.V1;
using global::Candid.Net.Encounters.V4;
using global::System.Text.Json.Serialization;

namespace Candid.Net.ChargeEntry.V1;

[Serializable]
public record CreateChargeEntryFromPreEncounterRequest
{
    /// <summary>
    /// Charge Entry data contains all the fields needed to create a professional or institutional encounter, but listed as optional. Candid will use this data when attempting to bundle multiple Charge Entries into a single encounter.
    /// </summary>
    [JsonPropertyName("data")]
    public required ChargeEntryData Data { get; set; }

    /// <summary>
    /// A client-specified unique ID to associate with this Charge Entry.
    /// This field should not contain PHI.
    /// </summary>
    [JsonPropertyName("charge_external_id")]
    public required string ChargeExternalId { get; set; }

    [JsonPropertyName("pre_encounter_patient_id")]
    public required string PreEncounterPatientId { get; set; }

    [JsonPropertyName("pre_encounter_appointment_ids")]
    public IEnumerable<string> PreEncounterAppointmentIds { get; set; } = new List<string>();

    /// <summary>
    /// Determines whether the resulting claim is professional or institutional. Defaults to professional if not provided.
    /// </summary>
    [JsonPropertyName("submission_expectation")]
    public EncounterSubmissionExpectation? SubmissionExpectation { get; set; }

    /// <summary>
    /// The status of the Charge Entry.
    /// </summary>
    [JsonPropertyName("status")]
    public required ChargeEntryStatus Status { get; set; }

    /// <summary>
    /// An optional string field denoting the originating system of the charge.
    /// </summary>
    [JsonPropertyName("originating_system")]
    public string? OriginatingSystem { get; set; }

    /// <summary>
    /// An optional string field denoting the user defined category of the claim creation.
    /// </summary>
    [JsonPropertyName("claim_creation_category")]
    public string? ClaimCreationCategory { get; set; }

    /// <summary>
    /// External URL reference that links to Charge Entry details within the external system (e.g. the EHR visit page). Send full URL format for the external link (e.g. https://emr_url.com/123).
    /// </summary>
    [JsonPropertyName("ehr_source_url")]
    public string? EhrSourceUrl { get; set; }

    /// <summary>
    /// Provide external attachment IDs which have been uploaded to Candid. They will be associated with the encounter at encounter creation time.
    /// </summary>
    [JsonPropertyName("attachment_external_document_ids")]
    public IEnumerable<string>? AttachmentExternalDocumentIds { get; set; }

    /// <summary>
    /// Key-value pairs that adhere to metadata schemas, describing the Charge Entry itself.
    /// Multiple metadata instances can be associated with a Charge Entry.
    /// These are not applied to the resulting encounter; use data.schema_instances for encounter metadata.
    /// </summary>
    [JsonPropertyName("metadata")]
    public IEnumerable<SchemaInstance>? Metadata { get; set; }

    /// <summary>
    /// The HL7 message type that produced this write. Used to differentiate post-submission update behavior. Sent by HL7 producers; null for manual / script writes.
    /// </summary>
    [JsonPropertyName("hl7_message_type")]
    public Hl7MessageType? Hl7MessageType { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
