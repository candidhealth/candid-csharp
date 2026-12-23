using global::Candid.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.PreEncounter.EligibilityChecks.V1;

[JsonConverter(typeof(PlanType.PlanTypeSerializer))]
[Serializable]
public readonly record struct PlanType : IStringEnum
{
    public static readonly PlanType StateMedicaid = new(Values.StateMedicaid);

    public static readonly PlanType MedicaidManagedCare = new(Values.MedicaidManagedCare);

    public static readonly PlanType Medicare = new(Values.Medicare);

    public static readonly PlanType MedicareAdvantage = new(Values.MedicareAdvantage);

    public static readonly PlanType MedicareSupplement = new(Values.MedicareSupplement);

    public static readonly PlanType Commercial = new(Values.Commercial);

    public static readonly PlanType Military = new(Values.Military);

    public static readonly PlanType Pace = new(Values.Pace);

    public static readonly PlanType PartDOnly = new(Values.PartDOnly);

    public PlanType(string value)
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
    public static PlanType FromCustom(string value)
    {
        return new PlanType(value);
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

    public static bool operator ==(PlanType value1, string value2) => value1.Value.Equals(value2);

    public static bool operator !=(PlanType value1, string value2) => !value1.Value.Equals(value2);

    public static explicit operator string(PlanType value) => value.Value;

    public static explicit operator PlanType(string value) => new(value);

    internal class PlanTypeSerializer : JsonConverter<PlanType>
    {
        public override PlanType Read(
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
            return new PlanType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            PlanType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override PlanType ReadAsPropertyName(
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
            return new PlanType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            PlanType value,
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
        public const string StateMedicaid = "STATE_MEDICAID";

        public const string MedicaidManagedCare = "MEDICAID_MANAGED_CARE";

        public const string Medicare = "MEDICARE";

        public const string MedicareAdvantage = "MEDICARE_ADVANTAGE";

        public const string MedicareSupplement = "MEDICARE_SUPPLEMENT";

        public const string Commercial = "COMMERCIAL";

        public const string Military = "MILITARY";

        public const string Pace = "PACE";

        public const string PartDOnly = "PART_D_ONLY";
    }
}
