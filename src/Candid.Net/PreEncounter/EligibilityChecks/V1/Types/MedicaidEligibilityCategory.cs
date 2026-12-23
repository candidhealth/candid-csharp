using global::Candid.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Candid.Net.PreEncounter.EligibilityChecks.V1;

[JsonConverter(typeof(MedicaidEligibilityCategory.MedicaidEligibilityCategorySerializer))]
[Serializable]
public readonly record struct MedicaidEligibilityCategory : IStringEnum
{
    public static readonly MedicaidEligibilityCategory Ssi = new(Values.Ssi);

    public static readonly MedicaidEligibilityCategory AgedBlindDisabled = new(
        Values.AgedBlindDisabled
    );

    public static readonly MedicaidEligibilityCategory SedWaiver = new(Values.SedWaiver);

    public static readonly MedicaidEligibilityCategory DisabilityWaiver = new(
        Values.DisabilityWaiver
    );

    public static readonly MedicaidEligibilityCategory LongTermCare = new(Values.LongTermCare);

    public static readonly MedicaidEligibilityCategory FosterCare = new(Values.FosterCare);

    public static readonly MedicaidEligibilityCategory Tanf = new(Values.Tanf);

    public static readonly MedicaidEligibilityCategory Chip = new(Values.Chip);

    public static readonly MedicaidEligibilityCategory Qmb = new(Values.Qmb);

    public static readonly MedicaidEligibilityCategory Slmb = new(Values.Slmb);

    public static readonly MedicaidEligibilityCategory Qi = new(Values.Qi);

    public static readonly MedicaidEligibilityCategory Qdwi = new(Values.Qdwi);

    public static readonly MedicaidEligibilityCategory MedicallyNeedy = new(Values.MedicallyNeedy);

    public static readonly MedicaidEligibilityCategory StarPlus = new(Values.StarPlus);

    public static readonly MedicaidEligibilityCategory TitleXix = new(Values.TitleXix);

    public static readonly MedicaidEligibilityCategory Star = new(Values.Star);

    public static readonly MedicaidEligibilityCategory Other = new(Values.Other);

    public MedicaidEligibilityCategory(string value)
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
    public static MedicaidEligibilityCategory FromCustom(string value)
    {
        return new MedicaidEligibilityCategory(value);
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

    public static bool operator ==(MedicaidEligibilityCategory value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(MedicaidEligibilityCategory value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(MedicaidEligibilityCategory value) => value.Value;

    public static explicit operator MedicaidEligibilityCategory(string value) => new(value);

    internal class MedicaidEligibilityCategorySerializer
        : JsonConverter<MedicaidEligibilityCategory>
    {
        public override MedicaidEligibilityCategory Read(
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
            return new MedicaidEligibilityCategory(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            MedicaidEligibilityCategory value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override MedicaidEligibilityCategory ReadAsPropertyName(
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
            return new MedicaidEligibilityCategory(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            MedicaidEligibilityCategory value,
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
        public const string Ssi = "SSI";

        public const string AgedBlindDisabled = "AGED_BLIND_DISABLED";

        public const string SedWaiver = "SED_WAIVER";

        public const string DisabilityWaiver = "DISABILITY_WAIVER";

        public const string LongTermCare = "LONG_TERM_CARE";

        public const string FosterCare = "FOSTER_CARE";

        public const string Tanf = "TANF";

        public const string Chip = "CHIP";

        public const string Qmb = "QMB";

        public const string Slmb = "SLMB";

        public const string Qi = "QI";

        public const string Qdwi = "QDWI";

        public const string MedicallyNeedy = "MEDICALLY_NEEDY";

        public const string StarPlus = "STAR_PLUS";

        public const string TitleXix = "TITLE_XIX";

        public const string Star = "STAR";

        public const string Other = "OTHER";
    }
}
