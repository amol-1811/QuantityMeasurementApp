namespace QuantityMeasurementApp.Models;

public sealed class LengthUnit : IMeasurable
{
    public static readonly LengthUnit Feet        = new("Feet",        12.0      );
    public static readonly LengthUnit Inches      = new("Inches",      1.0       );
    public static readonly LengthUnit Yards       = new("Yards",       36.0      );
    public static readonly LengthUnit Centimeters = new("Centimeters", 0.393701  );

    // instance fields
    private readonly string _name;
    private readonly double _conversionFactor;

    //private constructor to prevent external instantiation
    private LengthUnit(string name, double conversionFactor)
    {
        _name             = name;
        _conversionFactor = conversionFactor;
    }

    public double GetConversionFactor() => _conversionFactor;

    public double ConvertToBaseUnit(double value) =>
        Math.Round(value * _conversionFactor, 9);

    public double ConvertFromBaseUnit(double baseValue) =>
        Math.Round(baseValue / _conversionFactor, 3);

    public static double Convert(
        double value, LengthUnit sourceUnit, LengthUnit targetUnit)
    {
        if (!double.IsFinite(value))
            throw new ArgumentException(
                $"value must be finite. we got: {value}", nameof(value));
        double baseValue = sourceUnit.ConvertToBaseUnit(value);
        return targetUnit.ConvertFromBaseUnit(baseValue);
    }

    public bool SupportsArithmetic() => true;
    public void ValidateOperationSupport(string operation) { }  // no-op for Length

    public override string ToString() => _name;
}