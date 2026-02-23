namespace QuantityMeasurementApp.Models;

public enum LengthUnit
{
    Feet,
    Inches,
    Yards,
    Centimeters
}

public static class LengthUnitExtensions
{
    private static readonly Dictionary<LengthUnit, double> ConversionFactors = new()
    {
        { LengthUnit.Feet,        12.0      }, 
        { LengthUnit.Inches,      1.0       },
        { LengthUnit.Yards,       36.0      },
        { LengthUnit.Centimeters, 0.393701  }
    };

    public static double GetConversionFactor(this LengthUnit unit) =>
        ConversionFactors[unit];

    public static double ConvertToBaseUnit(this LengthUnit unit, double value) =>
        Math.Round(value * ConversionFactors[unit], 9);

    public static double ConvertFromBaseUnit(this LengthUnit unit, double baseValue) =>
        Math.Round(baseValue / ConversionFactors[unit], 3);
}