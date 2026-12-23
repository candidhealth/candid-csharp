using global::Candid.Net;
using global::Candid.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.PreEncounter.EligibilityChecks.V1;

[Serializable]
public record MedicaidFields : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("eligibility_category")]
    public MedicaidEligibilityCategoryDetails? EligibilityCategory { get; set; }

    [JsonPropertyName("is_expansion_adult")]
    public bool? IsExpansionAdult { get; set; }

    [JsonPropertyName("is_dual_eligible")]
    public bool? IsDualEligible { get; set; }

    [JsonPropertyName("is_qmb")]
    public bool? IsQmb { get; set; }

    [JsonPropertyName("renewal_date")]
    public DateOnly? RenewalDate { get; set; }

    [JsonPropertyName("renewal_date_source")]
    public MedicaidRenewalDateSource? RenewalDateSource { get; set; }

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
