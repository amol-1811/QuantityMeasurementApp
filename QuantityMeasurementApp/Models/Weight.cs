namespace QuantityMeasurementApp.Models;

public class Weight
{
    private readonly double _value;
    private readonly WeightUnit _unit;
    private const double Tolerance = 1e-4;

    public double Value => _value;
    public WeightUnit Unit => _unit;
    public Weight(double value, WeightUnit unit)
    {
        if (!double.IsFinite(value))
            throw new ArgumentException(
                $"value must be a finite number. we got: {value}", nameof(value));
        _value = value;
        _unit = unit;
    }
    private double ConvertToBaseUnit() =>
        _unit.ConvertToBaseUnit(_value);

    private static double ConvertFromBaseToTargetUnit(
        double weightInGrams, WeightUnit targetUnit) =>
        targetUnit.ConvertFromBaseUnit(weightInGrams); //delegation to WeightUnit extension method

    private bool Compare(Weight thatWeight) =>
        Math.Abs(ConvertToBaseUnit() - thatWeight.ConvertToBaseUnit()) < Tolerance;

    public Weight ConvertTo(WeightUnit targetUnit)
    {
        double baseValue = ConvertToBaseUnit();
        double convertedValue = ConvertFromBaseToTargetUnit(baseValue, targetUnit);
        return new Weight(convertedValue, targetUnit);
    }

    public Weight Add(Weight thatWeight)
    {
        ArgumentNullException.ThrowIfNull(thatWeight, nameof(thatWeight));
        return AddAndConvert(thatWeight, _unit);
    }

    public Weight Add(Weight weight, WeightUnit targetUnit)
    {
        ArgumentNullException.ThrowIfNull(weight, nameof(weight));
        return AddAndConvert(weight, targetUnit);
    }

    private Weight AddAndConvert(Weight weight, WeightUnit targetUnit)
    {
        double thisInBase = ConvertToBaseUnit();
        double otherInBase = weight.ConvertToBaseUnit();
        double sumInBase = thisInBase + otherInBase;
        double resultValue = ConvertFromBaseToTargetUnit(sumInBase, targetUnit);
        return new Weight(resultValue, targetUnit);
    }

    public static double Convert(double value, WeightUnit sourceUnit, WeightUnit targetUnit)
    {
        if (!double.IsFinite(value))
            throw new ArgumentException(
                $"value must be a finite number. we got: {value}", nameof(value));
        double baseValue = sourceUnit.ConvertToBaseUnit(value);
        return targetUnit.ConvertFromBaseUnit(baseValue);
    }

    public override bool Equals(object? obj)
    {
        if (this == obj) return true;
        if (obj is not Weight other) return false;
        return Compare(other);
    }

    public override int GetHashCode() =>
        HashCode.Combine(Math.Round(ConvertToBaseUnit(), 9));

    public override string ToString() => $"{_value} {_unit}";
}