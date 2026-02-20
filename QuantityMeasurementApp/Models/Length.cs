namespace QuantityMeasurementApp.Models;
public enum LengthUnit    // follows ocp - central enum for all length units
{
    Feet = 0,
    Inches = 1,
    Yards = 2,
    Centimeters = 3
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
        _value = value;
        _unit  = unit;
    }

    // converting this length to the base unit which is inches
    private double ConvertToBaseUnit() =>
        _value * ConversionFactors[_unit];

    public bool Compare(Length other) =>
        Math.Abs(ConvertToBaseUnit() - other.ConvertToBaseUnit()) < Tolerance;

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