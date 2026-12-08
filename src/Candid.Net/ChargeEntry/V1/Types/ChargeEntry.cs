using global::Candid.Net;
using global::Candid.Net.Core;
using global::Candid.Net.CustomSchemas.V1;
using global::Candid.Net.Encounters.V4;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.ChargeEntry.V1;

[Serializable]
public record ChargeEntry : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The status of the Charge Entry.
    /// </summary>
    [JsonPropertyName("status")]
    public required ChargeEntryStatus Status { get; set; }

    /// <summary>
    /// Charge Entry data contains all the fields needed to create a professional or institutional encounter, but listed as optional. Candid will use this data when attempting to bundle multiple Charge Entries into a single encounter.
    /// </summary>
    [JsonPropertyName("data")]
    public required ChargeEntryData Data { get; set; }

    /// <summary>
    /// Determines whether the resulting claim is professional or institutional.
    /// </summary>
    [JsonPropertyName("submission_expectation")]
    public required EncounterSubmissionExpectation SubmissionExpectation { get; set; }

    /// <summary>
    /// Date formatted as YYYY-MM-DD; eg: 2019-08-24.
    /// This date must be the local date in the timezone where the service occurred.
    /// </summary>
    [JsonPropertyName("date_of_service")]
    public DateOnly? DateOfService { get; set; }

    /// <summary>
    /// The patient ID from the external EMR platform for the patient.
    /// </summary>
    [JsonPropertyName("patient_external_id")]
    public required string PatientExternalId { get; set; }

    /// <summary>
    /// A client-specified unique ID to associate with this Charge Entry.
    /// This field should not contain PHI.
    /// </summary>
    [JsonPropertyName("charge_external_id")]
    public required string ChargeExternalId { get; set; }

    /// <summary>
    /// External URL reference that links to Charge Entry details within the external system (e.g. the EHR visit page). Send full URL format for the external link (e.g. https://emr_url.com/123).
    /// </summary>
    [JsonPropertyName("ehr_source_url")]
    public string? EhrSourceUrl { get; set; }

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
    /// Key-value pairs that adhere to metadata schemas, describing the Charge Entry itself.
    /// Multiple metadata instances can be associated with a Charge Entry.
    /// These are not applied to the resulting encounter; see data.schema_instances for encounter metadata.
    /// </summary>
    [JsonPropertyName("metadata")]
    public IEnumerable<SchemaInstance>? Metadata { get; set; }

    /// <summary>
    /// This list of updates will always return at most 1 update that is not resolved. The singular update will contain the difference between the updated charge and the created encounter.
    /// </summary>
    [JsonPropertyName("updates")]
    public IEnumerable<ChargeEntryPostBilledChange> Updates { get; set; } =
        new List<ChargeEntryPostBilledChange>();

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
