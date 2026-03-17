namespace QuantityMeasurementApp.Models;

public sealed class VolumeUnit : IMeasurable
{
    public static readonly VolumeUnit Millilitre = new("Millilitre", 0.001   );

    public static readonly VolumeUnit Litre      = new("Litre",      1.0     );

    public static readonly VolumeUnit Gallon     = new("Gallon",     3.78541 );

    
    private readonly string _name;
    private readonly double _conversionFactor;

    private VolumeUnit(string name, double conversionFactor)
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
        double value, VolumeUnit sourceUnit, VolumeUnit targetUnit)
    {
        if (!double.IsFinite(value))
            throw new ArgumentException(
                $"value must be finite. we got: {value}", nameof(value));
        double baseValue = sourceUnit.ConvertToBaseUnit(value);
        return targetUnit.ConvertFromBaseUnit(baseValue);
    }

    public bool SupportsArithmetic() => true;
    public void ValidateOperationSupport(string operation) { }  // no-op for Volume
    public override string ToString() => _name;
}