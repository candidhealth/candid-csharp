using global::Candid.Net;
using global::Candid.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.PreEncounter.EligibilityChecks.V1;

/// <summary>
/// An object representing the data for an MBI lookup response.
/// </summary>
[Serializable]
public record MbiLookupResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The patient's Medicare Beneficiary Identifier (MBI), read from the member ID field
    /// on Stedi's 271 response. May be absent, or present but outdated — see errors.
    /// </summary>
    [JsonPropertyName("mbi")]
    public string? Mbi { get; set; }

    /// <summary>
    /// The patient's Medicare Part A (hospital insurance) coverage status.
    /// </summary>
    [JsonPropertyName("part_a_status")]
    public string? PartAStatus { get; set; }

    /// <summary>
    /// The effective date for the patient's Medicare Part A coverage.
    /// </summary>
    [JsonPropertyName("part_a_effective_date")]
    public DateOnly? PartAEffectiveDate { get; set; }

    /// <summary>
    /// The patient's Medicare Part B (medical insurance) coverage status.
    /// </summary>
    [JsonPropertyName("part_b_status")]
    public string? PartBStatus { get; set; }

    /// <summary>
    /// The effective date for the patient's Medicare Part B coverage.
    /// </summary>
    [JsonPropertyName("part_b_effective_date")]
    public DateOnly? PartBEffectiveDate { get; set; }

    /// <summary>
    /// The name of the patient's Medicare Advantage plan, if enrolled in one. Stedi does not
    /// return the Medicare Advantage member ID; a follow-up check against the MA payer is required for that.
    /// </summary>
    [JsonPropertyName("medicare_advantage_plan")]
    public string? MedicareAdvantagePlan { get; set; }

    /// <summary>
    /// AAA errors returned alongside mbi. A code 72 (Invalid/Missing Subscriber/Insured ID) most often
    /// means CMS has rotated the patient's MBI since this one was recorded, but it is a general-purpose
    /// code and not exclusive to that cause.
    /// </summary>
    [JsonPropertyName("errors")]
    public IEnumerable<EligibilityCheckErrorDetails>? Errors { get; set; }

    /// <summary>
    /// Raw passthrough of Stedi's full 271 response.
    /// </summary>
    [JsonPropertyName("raw_response")]
    public object? RawResponse { get; set; }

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
