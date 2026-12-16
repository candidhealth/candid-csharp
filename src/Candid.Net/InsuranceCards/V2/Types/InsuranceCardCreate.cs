using global::Candid.Net;
using global::Candid.Net.Commons;
using global::Candid.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.InsuranceCards.V2;

[Serializable]
public record InsuranceCardCreate : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("member_id")]
    public required string MemberId { get; set; }

    [JsonPropertyName("payer_name")]
    public required string PayerName { get; set; }

    [JsonPropertyName("payer_id")]
    public required string PayerId { get; set; }

    [JsonPropertyName("rx_bin")]
    public string? RxBin { get; set; }

    [JsonPropertyName("rx_pcn")]
    public string? RxPcn { get; set; }

    [JsonPropertyName("image_url_front")]
    public string? ImageUrlFront { get; set; }

    [JsonPropertyName("image_url_back")]
    public string? ImageUrlBack { get; set; }

    /// <summary>
    /// Set to PAYER_PLAN_GROUP to use Payer Plans for automatic payer resolution. When set to PAYER_PLAN_GROUP, payer_id and payer_name are ignored and resolved from payer_plan_group_name, so any value may be passed for them. If payer_plan_group_id is also provided, it must belong to the resolved payer. See Payer Information documentation for details.
    /// </summary>
    [JsonPropertyName("emr_payer_crosswalk")]
    public EmrPayerCrosswalk? EmrPayerCrosswalk { get; set; }

    /// <summary>
    /// When using emr_payer_crosswalk set to PAYER_PLAN_GROUP, specify the payer plan name here. See Payer Information documentation for details.
    /// </summary>
    [JsonPropertyName("payer_plan_group_name")]
    public string? PayerPlanGroupName { get; set; }

    /// <summary>
    /// Box 11 on the CMS-1500 claim form.
    /// </summary>
    [JsonPropertyName("group_number")]
    public string? GroupNumber { get; set; }

    /// <summary>
    /// Box 11c on the CMS-1500 claim form.
    /// </summary>
    [JsonPropertyName("plan_name")]
    public string? PlanName { get; set; }

    [JsonPropertyName("plan_type")]
    public SourceOfPaymentCode? PlanType { get; set; }

    [JsonPropertyName("insurance_type")]
    public global::Candid.Net.Commons.InsuranceTypeCode? InsuranceType { get; set; }

    [JsonPropertyName("payer_plan_group_id")]
    public string? PayerPlanGroupId { get; set; }

    [JsonPropertyName("payer_address")]
    public StreetAddressLongZip? PayerAddress { get; set; }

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
