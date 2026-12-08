using global::Candid.Net;
using global::Candid.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.PreEncounter.EligibilityChecks.V1;

/// <summary>
/// Demographic information used to look up the patient's Medicare Beneficiary Identifier (MBI).
/// You must provide either ssn or address.state. Providing ssn generally yields a higher match rate.
/// </summary>
[Serializable]
public record MbiLookupSubscriber : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The subscriber's first name.
    /// </summary>
    [JsonPropertyName("first_name")]
    public required string FirstName { get; set; }

    /// <summary>
    /// The subscriber's last name.
    /// </summary>
    [JsonPropertyName("last_name")]
    public required string LastName { get; set; }

    /// <summary>
    /// The subscriber's date of birth, formatted as YYYYMMDD.
    /// </summary>
    [JsonPropertyName("date_of_birth")]
    public required string DateOfBirth { get; set; }

    /// <summary>
    /// The subscriber's Social Security Number (SSN). Preferred over address when available.
    /// </summary>
    [JsonPropertyName("ssn")]
    public string? Ssn { get; set; }

    /// <summary>
    /// The subscriber's address. Required when ssn is not provided.
    /// </summary>
    [JsonPropertyName("address")]
    public MbiLookupAddress? Address { get; set; }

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
