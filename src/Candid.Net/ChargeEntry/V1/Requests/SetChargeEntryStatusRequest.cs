using global::Candid.Net.Core;
using global::System.Text.Json.Serialization;

namespace Candid.Net.ChargeEntry.V1;

[Serializable]
public record SetChargeEntryStatusRequest
{
    /// <summary>
    /// The status to set on the Charge Entry.
    /// </summary>
    [JsonPropertyName("status")]
    public required ChargeEntryStatus Status { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
