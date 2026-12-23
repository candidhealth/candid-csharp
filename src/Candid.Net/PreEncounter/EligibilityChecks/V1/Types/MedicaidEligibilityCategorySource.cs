using global::Candid.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.PreEncounter.EligibilityChecks.V1;

[JsonConverter(
    typeof(MedicaidEligibilityCategorySource.MedicaidEligibilityCategorySourceSerializer)
)]
[Serializable]
public readonly record struct MedicaidEligibilityCategorySource : IStringEnum
{
    public static readonly MedicaidEligibilityCategorySource PlanInformation = new(
        Values.PlanInformation
    );

    public static readonly MedicaidEligibilityCategorySource BenefitsAdditionalInformation = new(
        Values.BenefitsAdditionalInformation
    );

    public static readonly MedicaidEligibilityCategorySource PlanName = new(Values.PlanName);

    public MedicaidEligibilityCategorySource(string value)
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
    public static MedicaidEligibilityCategorySource FromCustom(string value)
    {
        return new MedicaidEligibilityCategorySource(value);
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

    public static bool operator ==(MedicaidEligibilityCategorySource value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(MedicaidEligibilityCategorySource value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(MedicaidEligibilityCategorySource value) => value.Value;

    public static explicit operator MedicaidEligibilityCategorySource(string value) => new(value);

    internal class MedicaidEligibilityCategorySourceSerializer
        : JsonConverter<MedicaidEligibilityCategorySource>
    {
        public override MedicaidEligibilityCategorySource Read(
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
            return new MedicaidEligibilityCategorySource(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            MedicaidEligibilityCategorySource value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override MedicaidEligibilityCategorySource ReadAsPropertyName(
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
            return new MedicaidEligibilityCategorySource(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            MedicaidEligibilityCategorySource value,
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
        public const string PlanInformation = "PLAN_INFORMATION";

        public const string BenefitsAdditionalInformation = "BENEFITS_ADDITIONAL_INFORMATION";

        public const string PlanName = "PLAN_NAME";
    }
}
