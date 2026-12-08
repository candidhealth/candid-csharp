using global::Candid.Net;
using global::Candid.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.HealthCareCodeInformation.V1;

[Serializable]
public record OtherProcedureInformationNewOptional : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("other_procedure_code_qualifier")]
    public OtherProcedureInformationCodeQualifier? OtherProcedureCodeQualifier { get; set; }

    [JsonPropertyName("other_procedure_code")]
    public string? OtherProcedureCode { get; set; }

    [JsonPropertyName("other_procedure_date")]
    public DateOnly? OtherProcedureDate { get; set; }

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
