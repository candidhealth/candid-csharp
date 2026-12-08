using global::Candid.Net;
using global::Candid.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.HealthCareCodeInformation.V1;

/// <summary>
/// Fully optional variant of HealthCareCodeInformationCreate for use in claim preview data.
/// </summary>
[Serializable]
public record HealthCareCodeInformationCreateOptional : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("principal_diagnosis")]
    public PrincipalDiagnosisNewOptional? PrincipalDiagnosis { get; set; }

    [JsonPropertyName("other_diagnosis_information")]
    public IEnumerable<OtherDiagnosisInformationNewOptional>? OtherDiagnosisInformation { get; set; }

    [JsonPropertyName("admitting_diagnosis")]
    public AdmittingDiagnosisNewOptional? AdmittingDiagnosis { get; set; }

    [JsonPropertyName("patient_reasons_for_visit")]
    public IEnumerable<PatientReasonForVisitNewOptional>? PatientReasonsForVisit { get; set; }

    [JsonPropertyName("external_causes_of_injury")]
    public IEnumerable<ExternalCauseOfInjuryNewOptional>? ExternalCausesOfInjury { get; set; }

    [JsonPropertyName("diagnosis_related_groups")]
    public DiagnosisRelatedGroupNewOptional? DiagnosisRelatedGroups { get; set; }

    [JsonPropertyName("principal_procedure")]
    public PrincipalProcedureInformationNewOptional? PrincipalProcedure { get; set; }

    [JsonPropertyName("other_procedure_information")]
    public IEnumerable<OtherProcedureInformationNewOptional>? OtherProcedureInformation { get; set; }

    [JsonPropertyName("occurrence_span_information")]
    public IEnumerable<OccurrenceSpanInformationNewOptional>? OccurrenceSpanInformation { get; set; }

    [JsonPropertyName("occurrence_information")]
    public IEnumerable<OccurrenceInformationNewOptional>? OccurrenceInformation { get; set; }

    [JsonPropertyName("treatment_code_information")]
    public IEnumerable<TreatmentCodeInformationNewOptional>? TreatmentCodeInformation { get; set; }

    [JsonPropertyName("value_information")]
    public IEnumerable<ValueInformationNewOptional>? ValueInformation { get; set; }

    [JsonPropertyName("condition_information")]
    public IEnumerable<ConditionInformationNewOptional>? ConditionInformation { get; set; }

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
