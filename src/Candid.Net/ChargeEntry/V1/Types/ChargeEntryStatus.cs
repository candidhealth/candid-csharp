using global::Candid.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.ChargeEntry.V1;

[JsonConverter(typeof(ChargeEntryStatus.ChargeEntryStatusSerializer))]
[Serializable]
public readonly record struct ChargeEntryStatus : IStringEnum
{
    public static readonly ChargeEntryStatus Planned = new(Values.Planned);

    public static readonly ChargeEntryStatus NotBillable = new(Values.NotBillable);

    public static readonly ChargeEntryStatus Billable = new(Values.Billable);

    public static readonly ChargeEntryStatus Aborted = new(Values.Aborted);

    public static readonly ChargeEntryStatus EnteredInError = new(Values.EnteredInError);

    public ChargeEntryStatus(string value)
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
    public static ChargeEntryStatus FromCustom(string value)
    {
        return new ChargeEntryStatus(value);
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

    public static bool operator ==(ChargeEntryStatus value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ChargeEntryStatus value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ChargeEntryStatus value) => value.Value;

    public static explicit operator ChargeEntryStatus(string value) => new(value);

    internal class ChargeEntryStatusSerializer : JsonConverter<ChargeEntryStatus>
    {
        public override ChargeEntryStatus Read(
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
            return new ChargeEntryStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ChargeEntryStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ChargeEntryStatus ReadAsPropertyName(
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
            return new ChargeEntryStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ChargeEntryStatus value,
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
        public const string Planned = "planned";

        public const string NotBillable = "not-billable";

        public const string Billable = "billable";

        public const string Aborted = "aborted";

        public const string EnteredInError = "entered-in-error";
    }
}
