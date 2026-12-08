using global::Candid.Net;
using global::Candid.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.HealthCareCodeInformation.V1;

[Serializable]
public record OccurrenceSpanInformationNewOptional : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("occurrence_span_code_qualifier")]
    public OccurrenceSpanCodeQualifier? OccurrenceSpanCodeQualifier { get; set; }

    [JsonPropertyName("occurrence_span_code")]
    public string? OccurrenceSpanCode { get; set; }

    [JsonPropertyName("occurrence_span_date")]
    public Rd8DateOptional? OccurrenceSpanDate { get; set; }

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
