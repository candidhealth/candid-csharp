using global::Candid.Net;
using global::Candid.Net.Core;
using global::Candid.Net.Tasks.Commons;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.Tasks.V3;

[Serializable]
public record Task : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("task_id")]
    public required string TaskId { get; set; }

    [JsonPropertyName("encounter_id")]
    public required string EncounterId { get; set; }

    [JsonPropertyName("task_type")]
    public required TaskType TaskType { get; set; }

    [JsonPropertyName("description")]
    public required string Description { get; set; }

    [JsonPropertyName("blocks_claim_submission")]
    public required bool BlocksClaimSubmission { get; set; }

    [JsonPropertyName("external_id")]
    public required string ExternalId { get; set; }

    [JsonPropertyName("patient_name")]
    public required string PatientName { get; set; }

    [JsonPropertyName("patient_external_id")]
    public required string PatientExternalId { get; set; }

    [JsonPropertyName("payer_name")]
    public string? PayerName { get; set; }

    [JsonPropertyName("payer_id")]
    public string? PayerId { get; set; }

    [JsonPropertyName("status")]
    public required global::Candid.Net.Tasks.Commons.TaskStatus Status { get; set; }

    [JsonPropertyName("notes")]
    public IEnumerable<TaskNote> Notes { get; set; } = new List<TaskNote>();

    [JsonPropertyName("created_at")]
    public required DateTime CreatedAt { get; set; }

    /// <summary>
    /// The time of most recent update to the task only
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTime UpdatedAt { get; set; }

    /// <summary>
    /// The time of most recent update to the task or any of its notes
    /// </summary>
    [JsonPropertyName("agg_updated_at")]
    public required DateTime AggUpdatedAt { get; set; }

    [JsonPropertyName("date_of_service")]
    public required DateOnly DateOfService { get; set; }

    [JsonPropertyName("assignments")]
    public IEnumerable<TaskAssignment> Assignments { get; set; } = new List<TaskAssignment>();

    [JsonPropertyName("category")]
    public TaskCategory? Category { get; set; }

    [JsonPropertyName("configurable_rule_id")]
    public string? ConfigurableRuleId { get; set; }

    [JsonPropertyName("persisted_rule_id")]
    public string? PersistedRuleId { get; set; }

    [JsonPropertyName("agent_job_id")]
    public string? AgentJobId { get; set; }

    [JsonPropertyName("insight_id")]
    public string? InsightId { get; set; }

    [JsonPropertyName("organization_id")]
    public string? OrganizationId { get; set; }

    /// <summary>
    /// The ID of the user that created the task.
    /// </summary>
    [JsonPropertyName("created_by")]
    public string? CreatedBy { get; set; }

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
