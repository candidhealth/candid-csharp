using global::Candid.Net.Commons;
using global::Candid.Net.Core;
using global::System.Text.Json.Serialization;

namespace Candid.Net.Superbills.V1;

[Serializable]
public record CreateSuperbillRequest
{
    /// <summary>
    /// Empty string not allowed
    /// </summary>
    [JsonPropertyName("patient_external_id")]
    public required string PatientExternalId { get; set; }

    /// <summary>
    /// Minimum (inclusive) date selected for the superbill
    /// </summary>
    [JsonPropertyName("date_range_min")]
    public required DateOnly DateRangeMin { get; set; }

    /// <summary>
    /// Maximum (inclusive) date selected for the superbill
    /// </summary>
    [JsonPropertyName("date_range_max")]
    public required DateOnly DateRangeMax { get; set; }

    /// <summary>
    /// Address that will be displayed on the superbill as the 'Pay to' Address. If not provided this value will be set from available encounter data.
    /// </summary>
    [JsonPropertyName("pay_to_address")]
    public StreetAddressShortZip? PayToAddress { get; set; }

    /// <summary>
    /// Output format for the superbill. Defaults to DOCX if not specified.
    /// </summary>
    [JsonPropertyName("output_format")]
    public SuperbillOutputFormat? OutputFormat { get; set; }

    /// <summary>
    /// If true will include claims from any alternative patients the given patient_external_id has.
    /// </summary>
    [JsonPropertyName("include_merged_patient_data")]
    public bool? IncludeMergedPatientData { get; set; }

    /// <summary>
    /// If true, adjustment, insurance paid, patient responsibility, and balance amounts are shown for claims that are not yet finalized, reflecting their current state. These amounts may change as remaining payers adjudicate. Defaults to false, which shows these amounts only for finalized claims.
    /// </summary>
    [JsonPropertyName("include_unfinalized_claim_financials")]
    public bool? IncludeUnfinalizedClaimFinancials { get; set; }

    /// <summary>
    /// If true, each claim is followed by an itemized list of the payments and adjustments posted to it, in order by post date. Voided, reverted, and payer-reversed transactions are omitted. Only applies to claims whose financial amounts are shown (see include_unfinalized_claim_financials). Defaults to false.
    /// </summary>
    [JsonPropertyName("include_transaction_detail")]
    public bool? IncludeTransactionDetail { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
