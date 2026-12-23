using global::Candid.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.PreEncounter.EligibilityChecks.V1;

[JsonConverter(typeof(MedicaidRenewalDateSource.MedicaidRenewalDateSourceSerializer))]
[Serializable]
public readonly record struct MedicaidRenewalDateSource : IStringEnum
{
    public static readonly MedicaidRenewalDateSource Note = new(Values.Note);

    public static readonly MedicaidRenewalDateSource PlanDateCertification = new(
        Values.PlanDateCertification
    );

    public MedicaidRenewalDateSource(string value)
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
    public static MedicaidRenewalDateSource FromCustom(string value)
    {
        return new MedicaidRenewalDateSource(value);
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

    public static bool operator ==(MedicaidRenewalDateSource value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(MedicaidRenewalDateSource value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(MedicaidRenewalDateSource value) => value.Value;

    public static explicit operator MedicaidRenewalDateSource(string value) => new(value);

    internal class MedicaidRenewalDateSourceSerializer : JsonConverter<MedicaidRenewalDateSource>
    {
        public override MedicaidRenewalDateSource Read(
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
            return new MedicaidRenewalDateSource(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            MedicaidRenewalDateSource value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override MedicaidRenewalDateSource ReadAsPropertyName(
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
            return new MedicaidRenewalDateSource(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            MedicaidRenewalDateSource value,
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
        public const string Note = "NOTE";

        public const string PlanDateCertification = "PLAN_DATE_CERTIFICATION";
    }
}
