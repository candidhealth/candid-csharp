using global::Candid.Net.Core;
using global::Candid.Net.CustomSchemas.V1;
using global::System.Text.Json.Serialization;

namespace Candid.Net.ChargeEntry.V1;

[Serializable]
public record FindChargeEntriesByMetadataRequest
{
    /// <summary>
    /// Filter by metadata schema instances. This will return all Charge Entries whose top-level
    /// metadata matches any of the provided schema instances. Encounter metadata in data.schema_instances
    /// is not searched.
    /// </summary>
    [JsonPropertyName("metadata")]
    public IEnumerable<SchemaInstance> Metadata { get; set; } = new List<SchemaInstance>();

    /// <summary>
    /// Maximum number of entities per page, defaults to 100.
    /// </summary>
    [JsonPropertyName("limit")]
    public int? Limit { get; set; }

    [JsonPropertyName("page_token")]
    public string? PageToken { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
