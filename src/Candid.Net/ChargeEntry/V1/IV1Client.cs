using global::Candid.Net;
using global::Candid.Net.Core;

namespace Candid.Net.ChargeEntry.V1;

public partial interface IV1Client
{
    WithRawResponseTask<ChargeEntry> CreateAsync(
        CreateChargeEntryRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Create a Charge Entry from a pre-encounter patient and appointment. This endpoint is intended to be used by consumers who are managing
    /// patients and appointments in the pre-encounter service. Consumers who are not taking advantage
    /// of the pre-encounter service should use the standard create endpoint.
    ///
    /// At encounter creation time, information from the provided patient and appointment objects will be populated
    /// where applicable. In particular, the following fields are populated from the patient and appointment objects:
    ///   - Patient
    ///   - Referring Provider
    ///   - Subscriber Primary
    ///   - Subscriber Secondary
    ///   - Referral Number
    ///   - Responsible Party
    ///   - Guarantor
    ///
    /// Note that these fields should not be populated in the ChargeEntryData property of this endpoint, as they will be overwritten at encounter creation time.
    ///
    /// Utilizing this endpoint opts you into automatic updating of the encounter when the patient or appointment is updated, assuming the
    /// encounter has not already been submitted or adjudicated.
    /// </summary>
    WithRawResponseTask<ChargeEntry> CreateFromPreEncounterPatientAsync(
        CreateChargeEntryFromPreEncounterRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update a Charge Entry. The status of a Charge Entry cannot be changed through this endpoint; use set_status instead.
    /// </summary>
    WithRawResponseTask<ChargeEntry> UpdateAsync(
        string chargeEntryId,
        ChargeEntryUpdate request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Set the status of a Charge Entry. Only Charge Entries in the billable status are eligible to become claims.
    /// </summary>
    WithRawResponseTask<ChargeEntry> SetStatusAsync(
        string chargeEntryId,
        SetChargeEntryStatusRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ChargeEntry> GetAsync(
        string chargeEntryId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ChargeEntryPage> GetAllAsync(
        GetAllChargeEntriesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ChargeEntryPage> FindByMetadataAsync(
        FindChargeEntriesByMetadataRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
