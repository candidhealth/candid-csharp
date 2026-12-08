using global::Candid.Net;
using global::Candid.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.Commons;

[Serializable]
public record StreetAddressLongZip : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// 4-digit zip add-on code https://en.wikipedia.org/wiki/ZIP_Code#ZIP+4
    /// </summary>
    [JsonPropertyName("zip_plus_four_code")]
    public required string ZipPlusFourCode { get; set; }

    [JsonPropertyName("address1")]
    public required string Address1 { get; set; }

    [JsonPropertyName("address2")]
    public string? Address2 { get; set; }

    [JsonPropertyName("city")]
    public required string City { get; set; }

    [JsonPropertyName("state")]
    public required State State { get; set; }

    /// <summary>
    /// ISO 3166-1 alpha-2 country code, e.g. "CA". Any value other than "US" marks the address as international, in which case state must be FC and zip_code is a 3-15 character postal code.
    /// </summary>
    [JsonPropertyName("country")]
    public string? Country { get; set; }

    /// <summary>
    /// The province, territory, or region of an international address, e.g. "ON". Only set when country is a non-US country; required when country is "CA".
    /// </summary>
    [JsonPropertyName("administrative_area")]
    public string? AdministrativeArea { get; set; }

    /// <summary>
    /// 5-digit zip code, or a 3-15 character postal code for an international address
    /// </summary>
    [JsonPropertyName("zip_code")]
    public required string ZipCode { get; set; }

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
