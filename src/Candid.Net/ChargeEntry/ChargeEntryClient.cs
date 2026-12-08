using global::Candid.Net.Core;

namespace Candid.Net.ChargeEntry;

public partial class ChargeEntryClient : IChargeEntryClient
{
    private readonly RawClient _client;

    internal ChargeEntryClient(RawClient client)
    {
        _client = client;
        V1 = new global::Candid.Net.ChargeEntry.V1.V1Client(_client);
    }

    public global::Candid.Net.ChargeEntry.V1.IV1Client V1 { get; }
}
