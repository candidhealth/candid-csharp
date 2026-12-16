using global::Candid.Net;
using global::Candid.Net.Core;

namespace Candid.Net.Credentialing.V3;

public partial interface IV3Client
{
    WithRawResponseTask<FacilityCredentialingSpan> CreateFacilityAsync(
        FacilityCredentialingSpanCreate request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<FacilityCredentialingSpan> GetFacilityAsync(
        string facilityCredentialingId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<FacilityCredentialingSpanPage> GetAllFacilitiesAsync(
        GetAllFacilityCredentialingSpansRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Soft deletes a credentialing span rate from the system.
    /// </summary>
    WithRawResponseTask DeleteFacilityAsync(
        string facilityCredentialingId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<FacilityCredentialingSpan> UpdateFacilityAsync(
        string facilityCredentialingId,
        FacilityCredentialingSpanUpdate request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ProviderCredentialingSpan> CreateAsync(
        ProviderCredentialingSpanCreate request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ProviderCredentialingSpan> GetAsync(
        string providerCredentialingId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ProviderCredentialingSpanPage> GetAllAsync(
        GetAllProviderCredentialingSpansRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Soft deletes a credentialing span rate from the system.
    /// </summary>
    WithRawResponseTask DeleteAsync(
        string providerCredentialingId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Partially updates a credentialing span. Only fields included in the request are changed; omitted fields keep their current values.
    /// **Warning:** explicitly sending `null` for `start_date` clears that field in the database. Omit `start_date` entirely to leave it unchanged, and send a complete (PUT-style) representation in a single PATCH request rather than partial or empty field values.
    /// </summary>
    WithRawResponseTask<ProviderCredentialingSpan> UpdateAsync(
        string providerCredentialingId,
        ProviderCredentialingSpanUpdate request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
