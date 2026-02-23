namespace QuantityMeasurementApp.Models;

public class Length
{
    private readonly double _value;
    private readonly LengthUnit _unit;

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
    
    private double ConvertToBaseUnit() =>
        _unit.ConvertToBaseUnit(_value); //delegation to LengthUnit extension method

    private static double ConvertFromBaseToTargetUnit(
        double lengthInInches, LengthUnit targetUnit) =>
        targetUnit.ConvertFromBaseUnit(lengthInInches); //delegation to LengthUnit extension method

    public bool Compare(Length thatLength) =>
        Math.Abs(ConvertToBaseUnit() - thatLength.ConvertToBaseUnit()) < Tolerance;

    public Length ConvertTo(LengthUnit targetUnit)
    {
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
        double thisInBase = ConvertToBaseUnit();
        double otherInBase = length.ConvertToBaseUnit();
        double sumInBase = thisInBase + otherInBase;
        double resultValue = ConvertFromBaseToTargetUnit(sumInBase, targetUnit);
        return new Length(resultValue, targetUnit);
    }

    public static double Convert(double value, LengthUnit sourceUnit, LengthUnit targetUnit)
    {
        if (!double.IsFinite(value))
            throw new ArgumentException(
                $"value must be finite. we got: {value}", nameof(value));

        // delegate conversion to LengthUnit extension methods for single responsibility
        double baseValue = sourceUnit.ConvertToBaseUnit(value);
        return targetUnit.ConvertFromBaseUnit(baseValue);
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