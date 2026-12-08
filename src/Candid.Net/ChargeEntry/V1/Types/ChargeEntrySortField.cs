using global::Candid.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.ChargeEntry.V1;

[JsonConverter(typeof(ChargeEntrySortField.ChargeEntrySortFieldSerializer))]
[Serializable]
public readonly record struct ChargeEntrySortField : IStringEnum
{
    public static readonly ChargeEntrySortField CreatedAt = new(Values.CreatedAt);

    public static readonly ChargeEntrySortField DateOfService = new(Values.DateOfService);

    public ChargeEntrySortField(string value)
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
    public static ChargeEntrySortField FromCustom(string value)
    {
        return new ChargeEntrySortField(value);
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

    public static bool operator ==(ChargeEntrySortField value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ChargeEntrySortField value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ChargeEntrySortField value) => value.Value;

    public static explicit operator ChargeEntrySortField(string value) => new(value);

    internal class ChargeEntrySortFieldSerializer : JsonConverter<ChargeEntrySortField>
    {
        public override ChargeEntrySortField Read(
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
            return new ChargeEntrySortField(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ChargeEntrySortField value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ChargeEntrySortField ReadAsPropertyName(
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
            return new ChargeEntrySortField(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ChargeEntrySortField value,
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
        public const string CreatedAt = "created_at";

        public const string DateOfService = "date_of_service";
    }
}
