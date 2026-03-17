namespace QuantityMeasurementApp.Models;

public sealed class WeightUnit : IMeasurable
{
    public static readonly WeightUnit Milligram = new("Milligram", 0.001        );
    public static readonly WeightUnit Gram      = new("Gram",      1.0          );
    public static readonly WeightUnit Kilogram  = new("Kilogram",  1000.0       );
    public static readonly WeightUnit Pound     = new("Pound",     453.592      );
    public static readonly WeightUnit Tonne     = new("Tonne",     1_000_000.0  );

    private readonly string _name;
    private readonly double _conversionFactor;

    private WeightUnit(string name, double conversionFactor)
    {
        _name             = name;
        _conversionFactor = conversionFactor;
    }

    public double GetConversionFactor() => _conversionFactor;

    public double ConvertToBaseUnit(double value) =>
        Math.Round(value * _conversionFactor, 9);

    public double ConvertFromBaseUnit(double baseValue) =>
        Math.Round(baseValue / _conversionFactor, 2);

    public static double Convert(
        double value, WeightUnit sourceUnit, WeightUnit targetUnit)
    {
        if (!double.IsFinite(value))
            throw new ArgumentException(
                $"value must be finite. we got: {value}", nameof(value));
        double baseValue = sourceUnit.ConvertToBaseUnit(value);
        return targetUnit.ConvertFromBaseUnit(baseValue);
    }

    public bool SupportsArithmetic() => true;
    public void ValidateOperationSupport(string operation) { }  // no-op for Weight

    public override string ToString() => _name;
}