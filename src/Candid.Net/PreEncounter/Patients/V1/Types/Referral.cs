using global::Candid.Net;
using global::Candid.Net.Core;
using global::Candid.Net.PreEncounter.Common;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.PreEncounter.Patients.V1;

[Serializable]
public record Referral : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("provider")]
    public required ExternalProvider Provider { get; set; }

    [JsonPropertyName("referral_number")]
    public required string ReferralNumber { get; set; }

    [JsonPropertyName("period")]
    public Period? Period { get; set; }

    [JsonPropertyName("notes")]
    public string? Notes { get; set; }

    [JsonPropertyName("serviceFacility")]
    public PatientServiceFacility? ServiceFacility { get; set; }

    [JsonPropertyName("units")]
    public ReferralUnit? Units { get; set; }

    [JsonPropertyName("quantity")]
    public int? Quantity { get; set; }

    [JsonPropertyName("cptCodes")]
    public IEnumerable<string>? CptCodes { get; set; }

    [JsonPropertyName("applyForAllCptCodes")]
    public bool? ApplyForAllCptCodes { get; set; }

    /// <summary>
    /// When set, the referral will only apply to claims for this payer.
    /// </summary>
    [JsonPropertyName("payer_id")]
    public string? PayerId { get; set; }

    [JsonPropertyName("payer_name")]
    public string? PayerName { get; set; }

    /// <summary>
    /// When set, referrals with the same `utilization_group_id` are grouped. Grouped referrals must have the same referral number, provider, payer, units, quantity, period, service facility, and `apply_for_all_cpt_codes`. Send this field back on updates to keep a referral in its group, or send `null` to remove it.
    /// </summary>
    [JsonPropertyName("utilization_group_id")]
    public string? UtilizationGroupId { get; set; }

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
