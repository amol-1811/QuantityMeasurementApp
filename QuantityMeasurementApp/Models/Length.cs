namespace QuantityMeasurementApp.Models;

public enum LengthUnit    // follows ocp - central enum for all length units
{
    Feet,
    Inches,
    Yards,
    Centimeters
}
public class Length
{
    private readonly double _value;
    private readonly LengthUnit _unit;
    private static readonly Dictionary<LengthUnit, double> ConversionFactors = new()
    {
        { LengthUnit.Feet,        12.0      },   // 1ft  = 12.0 in
        { LengthUnit.Inches,      1.0       },   // 1 in = 1.0  in (base)
        { LengthUnit.Yards,       36.0      },   // 1yd = 36.0 in
        { LengthUnit.Centimeters, 0.393701  }    // 1cm  = 0.393701 in
    };

    // rprecision tolerance for floating-point comparisons
    private const double Tolerance = 1e-4;

    public Length(double value, LengthUnit unit)
    {
        if (!double.IsFinite(value))
            throw new ArgumentException(
                $"value must be a finite number. we got: {value}", nameof(value));
        _value = value;
        _unit = unit;
    }

    // converting this length to the base unit which is inches
    private double ConvertToBaseUnit() =>
        Math.Round(_value * ConversionFactors[_unit], 9);

    public bool Compare(Length thatLength) =>
        Math.Abs(ConvertToBaseUnit() - thatLength.ConvertToBaseUnit()) < Tolerance;

    public Length ConvertTo(LengthUnit targetUnit)
    {
        if (!ConversionFactors.ContainsKey(targetUnit))
            throw new ArgumentException(
                $"Unsupported target unit: {targetUnit}", nameof(targetUnit));

        // 1st -  normalize to base unit (Inches)
        double baseValue = ConvertToBaseUnit();
        // 2nd- convert from base to target unit
        double convertedValue = baseValue / ConversionFactors[targetUnit];
        // 3rd -  round to 2 decimal places
        double roundedValue = Math.Round(convertedValue, 2);
        // 4th - return new Length instance
        return new Length(roundedValue, targetUnit);
    }

    public static double Convert(double value, LengthUnit sourceUnit, LengthUnit targetUnit)
    {
        if (!double.IsFinite(value))
            throw new ArgumentException(
                $"value must be finite. we got: {value}", nameof(value));

        if (!ConversionFactors.ContainsKey(sourceUnit))
            throw new ArgumentException(
                $"Unsupported source unit: {sourceUnit}", nameof(sourceUnit));

        if (!ConversionFactors.ContainsKey(targetUnit))
            throw new ArgumentException(
                $"Unsupported target unit: {targetUnit}", nameof(targetUnit));
                
        double result = value * (ConversionFactors[sourceUnit] / ConversionFactors[targetUnit]);
        return Math.Round(result, 2);
    }


    public override bool Equals(object? obj)
    {
        if (this == obj) return true;

        if (obj is not Length other) return false;

        return Compare(other);
    }

    public override int GetHashCode() =>
        HashCode.Combine(Math.Round(ConvertToBaseUnit(), 9));

    public override string ToString() =>
        $"{_value} {_unit}";
}