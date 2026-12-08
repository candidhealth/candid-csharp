using global::Candid.Net;
using global::Candid.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.HealthCareCodeInformation.V1;

[Serializable]
public record PrincipalProcedureInformationNewOptional : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("principal_procedure_code_qualifier")]
    public PrincipalProcedureInformationCodeQualifier? PrincipalProcedureCodeQualifier { get; set; }

    [JsonPropertyName("principal_procedure_code")]
    public string? PrincipalProcedureCode { get; set; }

    [JsonPropertyName("procedure_date")]
    public DateOnly? ProcedureDate { get; set; }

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
