namespace QuantityMeasurementApp.Models;
    public enum WeightUnit
    {
        Miligram,
        Gram,
        Kilogram,
        Pound,
        Tonne
}

public static class WeightUnitExtensions
{
    private static readonly Dictionary<WeightUnit, double> ConversionFactors = new()
    {
        { WeightUnit.Miligram, 0.001     },
        { WeightUnit.Gram,     1.0       },
        { WeightUnit.Kilogram, 1000.0    },
        { WeightUnit.Pound,    453.592   },
        { WeightUnit.Tonne,    1_000_000 }
    };

    public static double GetConversionFactor(this WeightUnit unit) =>
        ConversionFactors[unit];

    public static double ConvertToBaseUnit(this WeightUnit unit, double value) =>
        Math.Round(value * ConversionFactors[unit], 9);

    public static double ConvertFromBaseUnit(this WeightUnit unit, double baseValue) =>
        Math.Round(baseValue / ConversionFactors[unit], 2);
}
