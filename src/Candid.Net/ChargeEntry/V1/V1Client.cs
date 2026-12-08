using global::Candid.Net;
using global::Candid.Net.Core;
using global::System.Text.Json;

namespace Candid.Net.ChargeEntry.V1;

public partial class V1Client : IV1Client
{
    private readonly RawClient _client;

    internal V1Client(RawClient client)
    {
        _client = client;
    }

    private async global::System.Threading.Tasks.Task<WithRawResponse<ChargeEntry>> CreateAsyncCore(
        CreateChargeEntryRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _headers = await new global::Candid.Net.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    BaseUrl = _client.Options.Environment.CandidApi,
                    Method = HttpMethod.Post,
                    Path = "/api/charge_entries/v1",
                    Body = request,
                    Headers = _headers,
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                var responseData = JsonUtils.Deserialize<ChargeEntry>(responseBody)!;
                return new WithRawResponse<ChargeEntry>()
                {
                    Data = responseData,
                    RawResponse = new global::Candid.Net.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new CandidApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e,
                    rawResponse: new global::Candid.Net.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    }
                );
            }
        }
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            throw new CandidApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody,
                rawResponse: new global::Candid.Net.RawResponse()
                {
                    StatusCode = response.Raw.StatusCode,
                    Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                    Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                }
            );
        }
    }

    private async global::System.Threading.Tasks.Task<
        WithRawResponse<ChargeEntry>
    > CreateFromPreEncounterPatientAsyncCore(
        CreateChargeEntryFromPreEncounterRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _headers = await new global::Candid.Net.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    BaseUrl = _client.Options.Environment.CandidApi,
                    Method = HttpMethod.Post,
                    Path = "/api/charge_entries/v1/create-from-pre-encounter",
                    Body = request,
                    Headers = _headers,
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                var responseData = JsonUtils.Deserialize<ChargeEntry>(responseBody)!;
                return new WithRawResponse<ChargeEntry>()
                {
                    Data = responseData,
                    RawResponse = new global::Candid.Net.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new CandidApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e,
                    rawResponse: new global::Candid.Net.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    }
                );
            }
        }
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            throw new CandidApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody,
                rawResponse: new global::Candid.Net.RawResponse()
                {
                    StatusCode = response.Raw.StatusCode,
                    Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                    Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                }
            );
        }
    }

    private async global::System.Threading.Tasks.Task<WithRawResponse<ChargeEntry>> UpdateAsyncCore(
        string chargeEntryId,
        ChargeEntryUpdate request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _headers = await new global::Candid.Net.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    BaseUrl = _client.Options.Environment.CandidApi,
                    Method = HttpMethodExtensions.Patch,
                    Path = string.Format(
                        "/api/charge_entries/v1/{0}",
                        ValueConvert.ToPathParameterString(chargeEntryId)
                    ),
                    Body = request,
                    Headers = _headers,
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                var responseData = JsonUtils.Deserialize<ChargeEntry>(responseBody)!;
                return new WithRawResponse<ChargeEntry>()
                {
                    Data = responseData,
                    RawResponse = new global::Candid.Net.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new CandidApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e,
                    rawResponse: new global::Candid.Net.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    }
                );
            }
        }
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            throw new CandidApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody,
                rawResponse: new global::Candid.Net.RawResponse()
                {
                    StatusCode = response.Raw.StatusCode,
                    Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                    Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                }
            );
        }
    }

    private async global::System.Threading.Tasks.Task<
        WithRawResponse<ChargeEntry>
    > SetStatusAsyncCore(
        string chargeEntryId,
        SetChargeEntryStatusRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _headers = await new global::Candid.Net.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    BaseUrl = _client.Options.Environment.CandidApi,
                    Method = HttpMethod.Post,
                    Path = string.Format(
                        "/api/charge_entries/v1/{0}/status",
                        ValueConvert.ToPathParameterString(chargeEntryId)
                    ),
                    Body = request,
                    Headers = _headers,
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                var responseData = JsonUtils.Deserialize<ChargeEntry>(responseBody)!;
                return new WithRawResponse<ChargeEntry>()
                {
                    Data = responseData,
                    RawResponse = new global::Candid.Net.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new CandidApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e,
                    rawResponse: new global::Candid.Net.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    }
                );
            }
        }
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            throw new CandidApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody,
                rawResponse: new global::Candid.Net.RawResponse()
                {
                    StatusCode = response.Raw.StatusCode,
                    Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                    Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                }
            );
        }
    }

    private async global::System.Threading.Tasks.Task<WithRawResponse<ChargeEntry>> GetAsyncCore(
        string chargeEntryId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _headers = await new global::Candid.Net.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    BaseUrl = _client.Options.Environment.CandidApi,
                    Method = HttpMethod.Get,
                    Path = string.Format(
                        "/api/charge_entries/v1/{0}",
                        ValueConvert.ToPathParameterString(chargeEntryId)
                    ),
                    Headers = _headers,
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                var responseData = JsonUtils.Deserialize<ChargeEntry>(responseBody)!;
                return new WithRawResponse<ChargeEntry>()
                {
                    Data = responseData,
                    RawResponse = new global::Candid.Net.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new CandidApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e,
                    rawResponse: new global::Candid.Net.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    }
                );
            }
        }
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            throw new CandidApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody,
                rawResponse: new global::Candid.Net.RawResponse()
                {
                    StatusCode = response.Raw.StatusCode,
                    Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                    Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                }
            );
        }
    }

    private async global::System.Threading.Tasks.Task<
        WithRawResponse<ChargeEntryPage>
    > GetAllAsyncCore(
        GetAllChargeEntriesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _queryString = new global::Candid.Net.Core.QueryStringBuilder.Builder(capacity: 42)
            .Add("limit", request.Limit)
            .Add("page_token", request.PageToken)
            .Add("sort", request.Sort)
            .Add("sort_direction", request.SortDirection)
            .Add("patient_external_id", request.PatientExternalId)
            .Add("charge_external_id", request.ChargeExternalId)
            .Add("status", request.Status)
            .Add("date_of_service_min", request.DateOfServiceMin)
            .Add("date_of_service_max", request.DateOfServiceMax)
            .Add("exclude_charges_linked_to_claims", request.ExcludeChargesLinkedToClaims)
            .Add("claim_ids", request.ClaimIds)
            .Add("claim_creation_ids", request.ClaimCreationIds)
            .Add("billing_provider_npis", request.BillingProviderNpis)
            .Add("service_facility_name", request.ServiceFacilityName)
            .Add("primary_payer_ids", request.PrimaryPayerIds)
            .Add("primary_payer_names", request.PrimaryPayerNames)
            .Add("rendering_provider_npis", request.RenderingProviderNpis)
            .Add("rendering_provider_names", request.RenderingProviderNames)
            .Add("supervising_provider_npis", request.SupervisingProviderNpis)
            .Add("supervising_provider_names", request.SupervisingProviderNames)
            .Add("claim_status", request.ClaimStatus)
            .Add("claim_creation_category", request.ClaimCreationCategory)
            .Add("tags", request.Tags)
            .Add("patient_names", request.PatientNames)
            .Add("patient_external_id_ranked_sort", request.PatientExternalIdRankedSort)
            .Add("status_ranked_sort", request.StatusRankedSort)
            .Add("charge_external_id_ranked_sort", request.ChargeExternalIdRankedSort)
            .Add("date_of_service_min_ranked_sort", request.DateOfServiceMinRankedSort)
            .Add("date_of_service_max_ranked_sort", request.DateOfServiceMaxRankedSort)
            .Add("claim_ids_ranked_sort", request.ClaimIdsRankedSort)
            .Add("claim_creation_ids_ranked_sort", request.ClaimCreationIdsRankedSort)
            .Add("billing_provider_npis_ranked_sort", request.BillingProviderNpisRankedSort)
            .Add("service_facility_name_ranked_sort", request.ServiceFacilityNameRankedSort)
            .Add("primary_payer_ids_ranked_sort", request.PrimaryPayerIdsRankedSort)
            .Add("primary_payer_names_ranked_sort", request.PrimaryPayerNamesRankedSort)
            .Add("rendering_provider_npis_ranked_sort", request.RenderingProviderNpisRankedSort)
            .Add("rendering_provider_names_ranked_sort", request.RenderingProviderNamesRankedSort)
            .Add("supervising_provider_npis_ranked_sort", request.SupervisingProviderNpisRankedSort)
            .Add(
                "supervising_provider_names_ranked_sort",
                request.SupervisingProviderNamesRankedSort
            )
            .Add("claim_creation_category_ranked_sort", request.ClaimCreationCategoryRankedSort)
            .Add("tags_ranked_sort", request.TagsRankedSort)
            .Add("patient_names_ranked_sort", request.PatientNamesRankedSort)
            .MergeAdditional(options?.AdditionalQueryParameters)
            .Build();
        var _headers = await new global::Candid.Net.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    BaseUrl = _client.Options.Environment.CandidApi,
                    Method = HttpMethod.Get,
                    Path = "/api/charge_entries/v1",
                    QueryString = _queryString,
                    Headers = _headers,
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                var responseData = JsonUtils.Deserialize<ChargeEntryPage>(responseBody)!;
                return new WithRawResponse<ChargeEntryPage>()
                {
                    Data = responseData,
                    RawResponse = new global::Candid.Net.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new CandidApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e,
                    rawResponse: new global::Candid.Net.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    }
                );
            }
        }
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            throw new CandidApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody,
                rawResponse: new global::Candid.Net.RawResponse()
                {
                    StatusCode = response.Raw.StatusCode,
                    Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                    Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                }
            );
        }
    }

    private async global::System.Threading.Tasks.Task<
        WithRawResponse<ChargeEntryPage>
    > FindByMetadataAsyncCore(
        FindChargeEntriesByMetadataRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _headers = await new global::Candid.Net.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    BaseUrl = _client.Options.Environment.CandidApi,
                    Method = HttpMethod.Post,
                    Path = "/api/charge_entries/v1/find-by-metadata",
                    Body = request,
                    Headers = _headers,
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                var responseData = JsonUtils.Deserialize<ChargeEntryPage>(responseBody)!;
                return new WithRawResponse<ChargeEntryPage>()
                {
                    Data = responseData,
                    RawResponse = new global::Candid.Net.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new CandidApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e,
                    rawResponse: new global::Candid.Net.RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    }
                );
            }
        }
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            throw new CandidApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody,
                rawResponse: new global::Candid.Net.RawResponse()
                {
                    StatusCode = response.Raw.StatusCode,
                    Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                    Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                }
            );
        }
    }

    /// <example><code>
    /// await client.ChargeEntry.V1.CreateAsync(
    ///     new CreateChargeEntryRequest
    ///     {
    ///         Data = new ChargeEntryData(),
    ///         ChargeExternalId = "charge_external_id",
    ///         PatientExternalId = "patient_external_id",
    ///         Status = ChargeEntryStatus.Planned,
    ///     }
    /// );
    /// </code></example>
    public WithRawResponseTask<ChargeEntry> CreateAsync(
        CreateChargeEntryRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<ChargeEntry>(
            CreateAsyncCore(request, options, cancellationToken)
        );
    }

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
    /// <example><code>
    /// await client.ChargeEntry.V1.CreateFromPreEncounterPatientAsync(
    ///     new CreateChargeEntryFromPreEncounterRequest
    ///     {
    ///         Data = new ChargeEntryData(),
    ///         ChargeExternalId = "charge_external_id",
    ///         PreEncounterPatientId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    ///         PreEncounterAppointmentIds = new List&lt;string&gt;()
    ///         {
    ///             "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    ///             "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    ///         },
    ///         Status = ChargeEntryStatus.Planned,
    ///     }
    /// );
    /// </code></example>
    public WithRawResponseTask<ChargeEntry> CreateFromPreEncounterPatientAsync(
        CreateChargeEntryFromPreEncounterRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<ChargeEntry>(
            CreateFromPreEncounterPatientAsyncCore(request, options, cancellationToken)
        );
    }

    /// <summary>
    /// Update a Charge Entry. The status of a Charge Entry cannot be changed through this endpoint; use set_status instead.
    /// </summary>
    /// <example><code>
    /// await client.ChargeEntry.V1.UpdateAsync(
    ///     "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    ///     new ChargeEntryUpdate()
    /// );
    /// </code></example>
    public WithRawResponseTask<ChargeEntry> UpdateAsync(
        string chargeEntryId,
        ChargeEntryUpdate request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<ChargeEntry>(
            UpdateAsyncCore(chargeEntryId, request, options, cancellationToken)
        );
    }

    /// <summary>
    /// Set the status of a Charge Entry. Only Charge Entries in the billable status are eligible to become claims.
    /// </summary>
    /// <example><code>
    /// await client.ChargeEntry.V1.SetStatusAsync(
    ///     "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    ///     new SetChargeEntryStatusRequest { Status = ChargeEntryStatus.Planned }
    /// );
    /// </code></example>
    public WithRawResponseTask<ChargeEntry> SetStatusAsync(
        string chargeEntryId,
        SetChargeEntryStatusRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<ChargeEntry>(
            SetStatusAsyncCore(chargeEntryId, request, options, cancellationToken)
        );
    }

    /// <example><code>
    /// await client.ChargeEntry.V1.GetAsync("d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32");
    /// </code></example>
    public WithRawResponseTask<ChargeEntry> GetAsync(
        string chargeEntryId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<ChargeEntry>(
            GetAsyncCore(chargeEntryId, options, cancellationToken)
        );
    }

    /// <example><code>
    /// await client.ChargeEntry.V1.GetAllAsync(new GetAllChargeEntriesRequest());
    /// </code></example>
    public WithRawResponseTask<ChargeEntryPage> GetAllAsync(
        GetAllChargeEntriesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<ChargeEntryPage>(
            GetAllAsyncCore(request, options, cancellationToken)
        );
    }

    /// <example><code>
    /// await client.ChargeEntry.V1.FindByMetadataAsync(
    ///     new FindChargeEntriesByMetadataRequest
    ///     {
    ///         Metadata = new List&lt;SchemaInstance&gt;()
    ///         {
    ///             new SchemaInstance
    ///             {
    ///                 SchemaId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    ///                 Content = new Dictionary&lt;string, object?&gt;()
    ///                 {
    ///                     {
    ///                         "content",
    ///                         new Dictionary&lt;object, object?&gt;() { { "key", "value" } }
    ///                     },
    ///                 },
    ///             },
    ///             new SchemaInstance
    ///             {
    ///                 SchemaId = "d5e9c84f-c2b2-4bf4-b4b0-7ffd7a9ffc32",
    ///                 Content = new Dictionary&lt;string, object?&gt;()
    ///                 {
    ///                     {
    ///                         "content",
    ///                         new Dictionary&lt;object, object?&gt;() { { "key", "value" } }
    ///                     },
    ///                 },
    ///             },
    ///         },
    ///     }
    /// );
    /// </code></example>
    public WithRawResponseTask<ChargeEntryPage> FindByMetadataAsync(
        FindChargeEntriesByMetadataRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<ChargeEntryPage>(
            FindByMetadataAsyncCore(request, options, cancellationToken)
        );
    }
}
