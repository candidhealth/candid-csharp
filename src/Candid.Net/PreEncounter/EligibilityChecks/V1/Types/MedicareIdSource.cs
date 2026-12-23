using global::Candid.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.PreEncounter.EligibilityChecks.V1;

[JsonConverter(typeof(MedicareIdSource.MedicareIdSourceSerializer))]
[Serializable]
public readonly record struct MedicareIdSource : IStringEnum
{
    public static readonly MedicareIdSource PlanInformationHicNumber = new(
        Values.PlanInformationHicNumber
    );

    public static readonly MedicareIdSource BenefitsHicNumber = new(Values.BenefitsHicNumber);

    public static readonly MedicareIdSource BenefitsInsurancePolicyNumber = new(
        Values.BenefitsInsurancePolicyNumber
    );

    public static readonly MedicareIdSource BenefitsMemberId = new(Values.BenefitsMemberId);

    public static readonly MedicareIdSource BenefitsPolicyNumber = new(Values.BenefitsPolicyNumber);

    public static readonly MedicareIdSource BenefitsRelatedEntityIdentificationValue = new(
        Values.BenefitsRelatedEntityIdentificationValue
    );

    public static readonly MedicareIdSource PlanInformationPriorIdNumber = new(
        Values.PlanInformationPriorIdNumber
    );

    public MedicareIdSource(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static MedicareIdSource FromCustom(string value)
    {
        return new MedicareIdSource(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(MedicareIdSource value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(MedicareIdSource value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(MedicareIdSource value) => value.Value;

    public static explicit operator MedicareIdSource(string value) => new(value);

    internal class MedicareIdSourceSerializer : JsonConverter<MedicareIdSource>
    {
        public override MedicareIdSource Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON value could not be read as a string."
                );
            return new MedicareIdSource(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            MedicareIdSource value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override MedicareIdSource ReadAsPropertyName(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON property name could not be read as a string."
                );
            return new MedicareIdSource(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            MedicareIdSource value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value);
        }
    }

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string PlanInformationHicNumber = "PLAN_INFORMATION_HIC_NUMBER";

        public const string BenefitsHicNumber = "BENEFITS_HIC_NUMBER";

        public const string BenefitsInsurancePolicyNumber = "BENEFITS_INSURANCE_POLICY_NUMBER";

        public const string BenefitsMemberId = "BENEFITS_MEMBER_ID";

        public const string BenefitsPolicyNumber = "BENEFITS_POLICY_NUMBER";

        public const string BenefitsRelatedEntityIdentificationValue =
            "BENEFITS_RELATED_ENTITY_IDENTIFICATION_VALUE";

        public const string PlanInformationPriorIdNumber = "PLAN_INFORMATION_PRIOR_ID_NUMBER";
    }
}
