using global::Candid.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.PreEncounter.EligibilityChecks.V1;

[JsonConverter(typeof(OtherCoverageKind.OtherCoverageKindSerializer))]
[Serializable]
public readonly record struct OtherCoverageKind : IStringEnum
{
    public static readonly OtherCoverageKind MedicarePartA = new(Values.MedicarePartA);

    public static readonly OtherCoverageKind MedicarePartB = new(Values.MedicarePartB);

    public static readonly OtherCoverageKind Medicare = new(Values.Medicare);

    public static readonly OtherCoverageKind MedicareAdvantage = new(Values.MedicareAdvantage);

    public static readonly OtherCoverageKind QualifiedMedicareBeneficiary = new(
        Values.QualifiedMedicareBeneficiary
    );

    public static readonly OtherCoverageKind Liability = new(Values.Liability);

    public static readonly OtherCoverageKind Commercial = new(Values.Commercial);

    public static readonly OtherCoverageKind Medicaid = new(Values.Medicaid);

    public static readonly OtherCoverageKind OtherPayer = new(Values.OtherPayer);

    public OtherCoverageKind(string value)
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
    public static OtherCoverageKind FromCustom(string value)
    {
        return new OtherCoverageKind(value);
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

    public static bool operator ==(OtherCoverageKind value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(OtherCoverageKind value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(OtherCoverageKind value) => value.Value;

    public static explicit operator OtherCoverageKind(string value) => new(value);

    internal class OtherCoverageKindSerializer : JsonConverter<OtherCoverageKind>
    {
        public override OtherCoverageKind Read(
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
            return new OtherCoverageKind(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            OtherCoverageKind value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override OtherCoverageKind ReadAsPropertyName(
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
            return new OtherCoverageKind(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            OtherCoverageKind value,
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
        public const string MedicarePartA = "MEDICARE_PART_A";

        public const string MedicarePartB = "MEDICARE_PART_B";

        public const string Medicare = "MEDICARE";

        public const string MedicareAdvantage = "MEDICARE_ADVANTAGE";

        public const string QualifiedMedicareBeneficiary = "QUALIFIED_MEDICARE_BENEFICIARY";

        public const string Liability = "LIABILITY";

        public const string Commercial = "COMMERCIAL";

        public const string Medicaid = "MEDICAID";

        public const string OtherPayer = "OTHER_PAYER";
    }
}
