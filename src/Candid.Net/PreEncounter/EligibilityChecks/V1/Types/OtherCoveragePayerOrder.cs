using global::Candid.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.PreEncounter.EligibilityChecks.V1;

[JsonConverter(typeof(OtherCoveragePayerOrder.OtherCoveragePayerOrderSerializer))]
[Serializable]
public readonly record struct OtherCoveragePayerOrder : IStringEnum
{
    public static readonly OtherCoveragePayerOrder Primary = new(Values.Primary);

    public static readonly OtherCoveragePayerOrder Secondary = new(Values.Secondary);

    public static readonly OtherCoveragePayerOrder Tertiary = new(Values.Tertiary);

    public static readonly OtherCoveragePayerOrder Unspecified = new(Values.Unspecified);

    public OtherCoveragePayerOrder(string value)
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
    public static OtherCoveragePayerOrder FromCustom(string value)
    {
        return new OtherCoveragePayerOrder(value);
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

    public static bool operator ==(OtherCoveragePayerOrder value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(OtherCoveragePayerOrder value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(OtherCoveragePayerOrder value) => value.Value;

    public static explicit operator OtherCoveragePayerOrder(string value) => new(value);

    internal class OtherCoveragePayerOrderSerializer : JsonConverter<OtherCoveragePayerOrder>
    {
        public override OtherCoveragePayerOrder Read(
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
            return new OtherCoveragePayerOrder(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            OtherCoveragePayerOrder value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override OtherCoveragePayerOrder ReadAsPropertyName(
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
            return new OtherCoveragePayerOrder(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            OtherCoveragePayerOrder value,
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
        public const string Primary = "PRIMARY";

        public const string Secondary = "SECONDARY";

        public const string Tertiary = "TERTIARY";

        public const string Unspecified = "UNSPECIFIED";
    }
}
