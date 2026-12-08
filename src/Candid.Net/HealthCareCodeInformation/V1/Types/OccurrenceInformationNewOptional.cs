using global::Candid.Net;
using global::Candid.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.HealthCareCodeInformation.V1;

[Serializable]
public record OccurrenceInformationNewOptional : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("occurrence_code_qualifier")]
    public OccurrenceInformationCodeQualifier? OccurrenceCodeQualifier { get; set; }

    [JsonPropertyName("occurrence_code")]
    public string? OccurrenceCode { get; set; }

    [JsonPropertyName("occurrence_date")]
    public DateOnly? OccurrenceDate { get; set; }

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
