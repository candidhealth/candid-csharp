using global::Candid.Net.Commons;
using global::Candid.Net.Core;
using global::System.Text.Json.Serialization;

namespace Candid.Net.Credentialing.V3;

[Serializable]
public record ProviderCredentialingSpanUpdate
{
    /// <summary>
    /// The ID of the billing provider for which the rendering provider is covered by the credentialing span.
    /// </summary>
    [JsonPropertyName("contracting_provider_id")]
    public string? ContractingProviderId { get; set; }

    /// <summary>
    /// The payer doing the credentialing.
    /// </summary>
    [JsonPropertyName("credentialing_payer")]
    public CredentialingCreatePayer? CredentialingPayer { get; set; }

    /// <summary>
    /// Start date of the credentialing span. Sending `null` explicitly clears the existing start date; omit this field to leave it unchanged.
    /// </summary>
    [JsonPropertyName("start_date")]
    public DateOnly? StartDate { get; set; }

    /// <summary>
    /// End date of the credentialing span.
    /// </summary>
    [JsonPropertyName("end_date")]
    public DateOnly? EndDate { get; set; }

    /// <summary>
    /// The states covered by the credentialing span. A span may be national and cover all states.
    /// </summary>
    [JsonPropertyName("regions")]
    public Regions? Regions { get; set; }

    /// <summary>
    /// Date that the credential paperwork was submitted.
    /// </summary>
    [JsonPropertyName("submitted_date")]
    public DateOnly? SubmittedDate { get; set; }

    /// <summary>
    /// Date that the payer loaded the credentialing span into their system.
    /// </summary>
    [JsonPropertyName("payer_loaded_date")]
    public DateOnly? PayerLoadedDate { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
