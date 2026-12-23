using global::Candid.Net;
using global::Candid.Net.Core;
using global::Candid.Net.PreEncounter.Common;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.PreEncounter.Patients.V1;

[Serializable]
public record Authorization : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("payer_id")]
    public required string PayerId { get; set; }

    [JsonPropertyName("payer_name")]
    public required string PayerName { get; set; }

    [JsonPropertyName("additional_payer_information")]
    public AdditionalPayerInformation? AdditionalPayerInformation { get; set; }

    [JsonPropertyName("authorization_number")]
    public required string AuthorizationNumber { get; set; }

    [JsonPropertyName("cpt_code")]
    public required string CptCode { get; set; }

    /// <summary>
    /// If true, then the authorization will apply for all claims for the payer that fall in range the `period`.
    /// </summary>
    [JsonPropertyName("apply_for_all_cpt_codes")]
    public bool? ApplyForAllCptCodes { get; set; }

    /// <summary>
    /// If true, indicates that prior authorization is not required and prior authorization number will not be set on the claim for this authorization.
    /// </summary>
    [JsonPropertyName("no_prior_authorization_required")]
    public bool? NoPriorAuthorizationRequired { get; set; }

    [JsonPropertyName("units")]
    public required AuthorizationUnit Units { get; set; }

    [JsonPropertyName("quantity")]
    public int? Quantity { get; set; }

    [JsonPropertyName("period")]
    public Period? Period { get; set; }

    [JsonPropertyName("notes")]
    public string? Notes { get; set; }

    /// <summary>
    /// The NPI of the billing provider for which this authorization applies.
    /// </summary>
    [JsonPropertyName("billing_provider_npi")]
    public string? BillingProviderNpi { get; set; }

    /// <summary>
    /// When set, specifies the service facility for which this authorization applies.
    /// </summary>
    [JsonPropertyName("service_facility")]
    public PatientServiceFacility? ServiceFacility { get; set; }

    /// <summary>
    /// When set, the authorization will only apply when at least one of these diagnosis codes is found on the claim/service lines (in addition to other criteria).
    /// </summary>
    [JsonPropertyName("dx_codes")]
    public IEnumerable<string>? DxCodes { get; set; }

    /// <summary>
    /// When set, authorizations with the same `utilization_group_id` share one utilization limit across their CPT codes. Grouped authorizations must have the same authorization number, payer, units, quantity, period, billing provider NPI, service facility, and dx codes. Send this field back on updates to keep an authorization in its group, or send `null` to remove it.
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
