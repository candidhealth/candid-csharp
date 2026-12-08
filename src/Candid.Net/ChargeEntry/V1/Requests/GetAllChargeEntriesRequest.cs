using global::Candid.Net.Claims;
using global::Candid.Net.Core;
using global::System.Text.Json.Serialization;

namespace Candid.Net.ChargeEntry.V1;

[Serializable]
public record GetAllChargeEntriesRequest
{
    /// <summary>
    /// Maximum number of entities per page, defaults to 100.
    /// </summary>
    [JsonIgnore]
    public int? Limit { get; set; }

    [JsonIgnore]
    public string? PageToken { get; set; }

    /// <summary>
    /// Defaults to created_at.
    /// </summary>
    [JsonIgnore]
    public ChargeEntrySortField? Sort { get; set; }

    /// <summary>
    /// Sort direction. Defaults to descending order if not provided.
    /// </summary>
    [JsonIgnore]
    public global::Candid.Net.Commons.SortDirection? SortDirection { get; set; }

    /// <summary>
    /// The patient ID from the external EMR platform for the patient.
    /// </summary>
    [JsonIgnore]
    public string? PatientExternalId { get; set; }

    /// <summary>
    /// A client-specified unique ID to associate with this Charge Entry.
    /// This field should not contain PHI.
    /// </summary>
    [JsonIgnore]
    public string? ChargeExternalId { get; set; }

    /// <summary>
    /// The status of the Charge Entries.
    /// </summary>
    [JsonIgnore]
    public ChargeEntryStatus? Status { get; set; }

    /// <summary>
    /// Date formatted as YYYY-MM-DD; eg: 2019-08-24.
    /// This date must be the local date in the timezone where the service occurred.
    /// </summary>
    [JsonIgnore]
    public DateOnly? DateOfServiceMin { get; set; }

    /// <summary>
    /// Date formatted as YYYY-MM-DD; eg: 2019-08-24.
    /// This date must be the local date in the timezone where the service occurred.
    /// </summary>
    [JsonIgnore]
    public DateOnly? DateOfServiceMax { get; set; }

    /// <summary>
    /// Whether to exclude Charge Entries which are part of a claim creation.
    /// </summary>
    [JsonIgnore]
    public bool? ExcludeChargesLinkedToClaims { get; set; }

    /// <summary>
    /// A list of claim IDs to filter by. This will return all Charge Entries that have a resulting claim with one of the IDs in this list.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> ClaimIds { get; set; } = new List<string>();

    /// <summary>
    /// A list of Claim Creation IDs to filter by.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> ClaimCreationIds { get; set; } = new List<string>();

    /// <summary>
    /// A list of billing provider NPIs to filter by. This will return all Charge Entries with one of the NPIs in this list.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> BillingProviderNpis { get; set; } = new List<string>();

    /// <summary>
    /// A string to filter by. This will return all Charge Entries with this service facility name.
    /// </summary>
    [JsonIgnore]
    public string? ServiceFacilityName { get; set; }

    /// <summary>
    /// A list of primary payer IDs to filter by. This will return all Charge Entries with one of the primary payer IDs in this list.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> PrimaryPayerIds { get; set; } = new List<string>();

    /// <summary>
    /// A list of primary payer names to filter by. This will return all Charge Entries with one of the names.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> PrimaryPayerNames { get; set; } = new List<string>();

    /// <summary>
    /// A list of rendering provider NPIs to filter by. This will return all Charge Entries with one of the NPIs in this list.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> RenderingProviderNpis { get; set; } = new List<string>();

    /// <summary>
    /// A list of rendering provider names to filter by. This will return all Charge Entries with one of the names in this list.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> RenderingProviderNames { get; set; } = new List<string>();

    /// <summary>
    /// A list of supervising provider NPIs to filter by. This will return all Charge Entries with one of the NPIs in this list.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> SupervisingProviderNpis { get; set; } = new List<string>();

    /// <summary>
    /// A list of supervising provider names to filter by. This will return all Charge Entries with one of the names in this list.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> SupervisingProviderNames { get; set; } = new List<string>();

    /// <summary>
    /// The status of the claim to filter by created from charge capture bundle.
    /// </summary>
    [JsonIgnore]
    public ClaimStatus? ClaimStatus { get; set; }

    /// <summary>
    /// A list of claim creation categories to filter by. This will return all Charge Entries which are in a claim creation with one of the categories in this list.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> ClaimCreationCategory { get; set; } = new List<string>();

    /// <summary>
    /// A list of tags to filter by. This will return all Charge Entries with one of the tags.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> Tags { get; set; } = new List<string>();

    /// <summary>
    /// A list of patient names to filter by. This will return all Charge Entries with one of the names.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> PatientNames { get; set; } = new List<string>();

    /// <summary>
    /// The patient ID from the external EMR platform for the patient to show first.
    /// </summary>
    [JsonIgnore]
    public string? PatientExternalIdRankedSort { get; set; }

    /// <summary>
    /// The Charge Entry status to show first.
    /// </summary>
    [JsonIgnore]
    public ChargeEntryStatus? StatusRankedSort { get; set; }

    /// <summary>
    /// A client-specified unique ID to show first.
    /// This field should not contain PHI.
    /// </summary>
    [JsonIgnore]
    public string? ChargeExternalIdRankedSort { get; set; }

    /// <summary>
    /// Date formatted as YYYY-MM-DD; eg: 2019-08-24.
    /// This date must be the local date in the timezone where the service occurred.
    /// </summary>
    [JsonIgnore]
    public DateOnly? DateOfServiceMinRankedSort { get; set; }

    /// <summary>
    /// Date formatted as YYYY-MM-DD; eg: 2019-08-24.
    /// This date must be the local date in the timezone where the service occurred.
    /// </summary>
    [JsonIgnore]
    public DateOnly? DateOfServiceMaxRankedSort { get; set; }

    /// <summary>
    /// A list of claim IDs to show first. This will show all Charge Entries that have a resulting claim with one of the IDs in this list first.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> ClaimIdsRankedSort { get; set; } = new List<string>();

    /// <summary>
    /// A list of Claim Creation IDs to show first.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> ClaimCreationIdsRankedSort { get; set; } = new List<string>();

    /// <summary>
    /// A list of billing provider NPIs to show first. This will show all Charge Entries with one of the NPIs in this list first.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> BillingProviderNpisRankedSort { get; set; } = new List<string>();

    /// <summary>
    /// A string to show first. This will show all Charge Entries with this service facility name first.
    /// </summary>
    [JsonIgnore]
    public string? ServiceFacilityNameRankedSort { get; set; }

    /// <summary>
    /// A list of primary payer IDs to show first. This will show all Charge Entries with one of the primary payer IDs in this list first.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> PrimaryPayerIdsRankedSort { get; set; } = new List<string>();

    /// <summary>
    /// A list of primary payer names to show first. This will show all Charge Entries with one of the names first.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> PrimaryPayerNamesRankedSort { get; set; } = new List<string>();

    /// <summary>
    /// A list of rendering provider NPIs to show first. This will show all Charge Entries with one of the NPIs in this list first.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> RenderingProviderNpisRankedSort { get; set; } = new List<string>();

    /// <summary>
    /// A list of rendering provider names to show first. This will show all Charge Entries with one of the names in this list first.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> RenderingProviderNamesRankedSort { get; set; } = new List<string>();

    /// <summary>
    /// A list of supervising provider NPIs to show first. This will show all Charge Entries with one of the NPIs in this list first.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> SupervisingProviderNpisRankedSort { get; set; } = new List<string>();

    /// <summary>
    /// A list of supervising provider names to show first. This will show all Charge Entries with one of the names in this list first.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> SupervisingProviderNamesRankedSort { get; set; } =
        new List<string>();

    /// <summary>
    /// A list of claim creation categories to show first.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> ClaimCreationCategoryRankedSort { get; set; } = new List<string>();

    /// <summary>
    /// A list of tags to show first. This will show all Charge Entries with one of the tags first.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> TagsRankedSort { get; set; } = new List<string>();

    /// <summary>
    /// A list of patient names to show first. This will show all Charge Entries with one of the names first.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> PatientNamesRankedSort { get; set; } = new List<string>();

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
