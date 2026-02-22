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

    //this is helper method extracted to avoid duplication between ConvertTo and Add() 
    private static double ConvertFromBaseToTargetUnit(
        double lengthInInches, LengthUnit targetUnit) =>
        Math.Round(lengthInInches / ConversionFactors[targetUnit], 3);

    public bool Compare(Length thatLength) =>
        Math.Abs(ConvertToBaseUnit() - thatLength.ConvertToBaseUnit()) < Tolerance;

    public Length ConvertTo(LengthUnit targetUnit)
    {
        if (!ConversionFactors.ContainsKey(targetUnit))
            throw new ArgumentException(
                $"Unsupported target unit: {targetUnit}", nameof(targetUnit));

        double baseValue = ConvertToBaseUnit();
        double convertedValue = ConvertFromBaseToTargetUnit(baseValue, targetUnit);
        return new Length(convertedValue, targetUnit);
    }

    public Length Add(Length thatLength)
    {
        ArgumentNullException.ThrowIfNull(thatLength, nameof(thatLength));
        return AddAndConvert(thatLength, _unit);
    }

    public Length Add(Length length, LengthUnit targetUnit)
    {
        ArgumentNullException.ThrowIfNull(length, nameof(length));
        return AddAndConvert(length, targetUnit);
    }

    private Length AddAndConvert(Length length, LengthUnit targetUnit)
    {
        // convert both lengths to the base unit (inches) perform addition then convert back to target unit
        double thisInBase = ConvertToBaseUnit();
        double otherInBase = length.ConvertToBaseUnit();

        // sum in base unit (inches)
        double sumInBase = thisInBase + otherInBase;

        // convert the sum from base unit to target unit
        double resultValue = ConvertFromBaseToTargetUnit(sumInBase, targetUnit);

        // return new Length with the result value and target unit
        return new Length(resultValue, targetUnit);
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