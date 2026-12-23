using global::Candid.Net;
using global::Candid.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.PreEncounter.EligibilityChecks.V1;

/// <summary>
/// Another coverage the payer reported on a code R (other or additional payer) benefit line.
/// </summary>
[Serializable]
public record OtherCoverage : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("kind")]
    public required OtherCoverageKind Kind { get; set; }

    [JsonPropertyName("payer_order")]
    public required OtherCoveragePayerOrder PayerOrder { get; set; }

    [JsonPropertyName("insurance_type_code")]
    public string? InsuranceTypeCode { get; set; }

    [JsonPropertyName("entity_name")]
    public string? EntityName { get; set; }

    /// <summary>
    /// The related entity's role on the line, e.g. Payer or Primary Payer.
    /// </summary>
    [JsonPropertyName("entity_role")]
    public string? EntityRole { get; set; }

    /// <summary>
    /// X12 qualifier for what kind of ID entity_identification_value holds, e.g. PI (payer ID).
    /// </summary>
    [JsonPropertyName("entity_identification")]
    public string? EntityIdentification { get; set; }

    [JsonPropertyName("entity_identification_value")]
    public string? EntityIdentificationValue { get; set; }

    [JsonPropertyName("service_type_codes")]
    public IEnumerable<string>? ServiceTypeCodes { get; set; }

    [JsonPropertyName("policy_number")]
    public string? PolicyNumber { get; set; }

    [JsonPropertyName("member_id")]
    public string? MemberId { get; set; }

    [JsonPropertyName("start_date")]
    public DateOnly? StartDate { get; set; }

    [JsonPropertyName("end_date")]
    public DateOnly? EndDate { get; set; }

    [JsonPropertyName("notes")]
    public IEnumerable<string>? Notes { get; set; }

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
