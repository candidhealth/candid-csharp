using global::Candid.Net;
using global::Candid.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.X12.V1;

/// <summary>
/// Fully optional variant of TypeOfBillCompositeUpdate for deep-optional contexts such as
/// claim preview. Set either raw_code or the three composite fields (type_of_facility,
/// type_of_care, frequency_code). If both are provided, raw_code takes precedence.
/// </summary>
[Serializable]
public record TypeOfBillCompositeUpdateOptional : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Full 4-digit type of bill code, starting with a leading 0.
    /// </summary>
    [JsonPropertyName("raw_code")]
    public string? RawCode { get; set; }

    /// <summary>
    /// The FL04 Institutional type of facility code (second digit of the composite code).
    /// </summary>
    [JsonPropertyName("type_of_facility")]
    public TypeOfFacilityCode? TypeOfFacility { get; set; }

    /// <summary>
    /// The FL04 Institutional type of care code (third digit of the composite code).
    /// </summary>
    [JsonPropertyName("type_of_care")]
    public TypeOfCareCode? TypeOfCare { get; set; }

    /// <summary>
    /// The FL04 Institutional frequency code (fourth digit of the composite code).
    /// </summary>
    [JsonPropertyName("frequency_code")]
    public TypeOfBillFrequencyCode? FrequencyCode { get; set; }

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
