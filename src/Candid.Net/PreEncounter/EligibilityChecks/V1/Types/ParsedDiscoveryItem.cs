using global::Candid.Net;
using global::Candid.Net.Core;
using global::Candid.Net.PreEncounter.Coverages.V1;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.PreEncounter.EligibilityChecks.V1;

[Serializable]
public record ParsedDiscoveryItem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("confidence")]
    public Confidence? Confidence { get; set; }

    [JsonPropertyName("eligibility_status")]
    public required EligibilityStatus EligibilityStatus { get; set; }

    [JsonPropertyName("plan_metadata")]
    public PlanMetadata? PlanMetadata { get; set; }

    [JsonPropertyName("benefits")]
    public CoverageBenefits? Benefits { get; set; }

    [JsonPropertyName("other_coverages")]
    public IEnumerable<OtherCoverage>? OtherCoverages { get; set; }

    [JsonPropertyName("medicaid_fields")]
    public MedicaidFields? MedicaidFields { get; set; }

    [JsonPropertyName("medicare_id")]
    public MedicareId? MedicareId { get; set; }

    [JsonPropertyName("plan_type")]
    public PlanType? PlanType { get; set; }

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
