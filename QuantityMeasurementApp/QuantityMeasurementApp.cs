using QuantityMeasurementApp.Models;

namespace QuantityMeasurementApp;

public class QuantityMeasurementApp
{
    public class Feet(double value) : Measurement<Feet>(value)
    {
        public override string ToString() => $"{_value} ft";
    }

    public class Inches(double value) : Measurement<Inches>(value)
    {
        public override string ToString() => $"{_value} in";
    }

    public static bool DemonstrateEquality<U>(
        Quantity<U> quantity1, Quantity<U> quantity2)
        where U : IMeasurable
    {
        bool result = quantity1.Equals(quantity2);
        string category = typeof(U).Name.Replace("Unit", "");
        Console.WriteLine(
            $"The two {category.ToLower()} measurements are {(result ? "equal" : "not equal")}.");
        return result;
    }

    public static Quantity<U> DemonstrateConversion<U>(
        Quantity<U> quantity, U targetUnit)
        where U : IMeasurable
    {
        Quantity<U> converted = quantity.ConvertTo(targetUnit);
        Console.WriteLine($"Converting [{quantity}] → [{converted}]");
        return converted;
    }

    public static Quantity<U> DemonstrateAddition<U>(
        Quantity<U> quantity1, Quantity<U> quantity2, U targetUnit)
        where U : IMeasurable
    {
        Quantity<U> result = quantity1.Add(quantity2, targetUnit);
        Console.WriteLine(
            $"Adding [{quantity1}] + [{quantity2}] in {targetUnit} → [{result}]");
        return result;
    }

    public static Quantity<U> DemonstrateSubtraction<U>(
        Quantity<U> quantity1, Quantity<U> quantity2)
        where U : IMeasurable
    {
        Quantity<U> result = quantity1.Subtract(quantity2);
        Console.WriteLine($"Subtracting [{quantity1}] - [{quantity2}] → [{result}]");
        return result;
    }

    public static Quantity<U> DemonstrateSubtraction<U>(
        Quantity<U> quantity1, Quantity<U> quantity2, U targetUnit)
        where U : IMeasurable
    {
        Quantity<U> result = quantity1.Subtract(quantity2, targetUnit);
        Console.WriteLine(
            $"Subtracting [{quantity1}] - [{quantity2}] in {targetUnit} → [{result}]");
        return result;
    }

    public static double DemonstrateDivision<U>(
        Quantity<U> quantity1, Quantity<U> quantity2)
        where U : IMeasurable
    {
        double result = quantity1.Divide(quantity2);
        Console.WriteLine($"Dividing [{quantity1}] ÷ [{quantity2}] → {result}");
        return result;
    }

    

    public static void Main(string[] args)
    {
        Console.WriteLine("--- Subtraction & Division  ---\n");

        Console.WriteLine("--- Length Subtraction ---");
        DemonstrateSubtraction(
            new Quantity<LengthUnit>(10.0, LengthUnit.Feet),
            new Quantity<LengthUnit>(6.0,  LengthUnit.Inches));
        DemonstrateSubtraction(
            new Quantity<LengthUnit>(10.0, LengthUnit.Feet),
            new Quantity<LengthUnit>(6.0,  LengthUnit.Inches),
            LengthUnit.Inches);

        Console.WriteLine("\n--- Weight Subtraction ---");
        DemonstrateSubtraction(
            new Quantity<WeightUnit>(10.0,  WeightUnit.Kilogram),
            new Quantity<WeightUnit>(5000.0, WeightUnit.Gram));
        DemonstrateSubtraction(
            new Quantity<WeightUnit>(10.0,  WeightUnit.Kilogram),
            new Quantity<WeightUnit>(5000.0, WeightUnit.Gram),
            WeightUnit.Gram);

        Console.WriteLine("\n--- Volume Subtraction ---");
        DemonstrateSubtraction(
            new Quantity<VolumeUnit>(5.0, VolumeUnit.Litre),
            new Quantity<VolumeUnit>(500.0, VolumeUnit.Millilitre));
        DemonstrateSubtraction(
            new Quantity<VolumeUnit>(5.0, VolumeUnit.Litre),
            new Quantity<VolumeUnit>(2.0,  VolumeUnit.Litre),
            VolumeUnit.Millilitre);

        Console.WriteLine("\n--- Length Division ---");
        DemonstrateDivision(
            new Quantity<LengthUnit>(10.0, LengthUnit.Feet),
            new Quantity<LengthUnit>(2.0,  LengthUnit.Feet));
        DemonstrateDivision(
            new Quantity<LengthUnit>(24.0, LengthUnit.Inches),
            new Quantity<LengthUnit>(2.0,  LengthUnit.Feet));

        Console.WriteLine("\n--- Weight Division ---");
        DemonstrateDivision(
            new Quantity<WeightUnit>(10.0, WeightUnit.Kilogram),
            new Quantity<WeightUnit>(5.0,  WeightUnit.Kilogram));
        DemonstrateDivision(
            new Quantity<WeightUnit>(2000.0, WeightUnit.Gram),
            new Quantity<WeightUnit>(1.0,    WeightUnit.Kilogram));

        Console.WriteLine("\n--- Volume Division ---");
        DemonstrateDivision(
            new Quantity<VolumeUnit>(5.0,  VolumeUnit.Litre),
            new Quantity<VolumeUnit>(10.0, VolumeUnit.Litre));
        DemonstrateDivision(
            new Quantity<VolumeUnit>(1000.0, VolumeUnit.Millilitre),
            new Quantity<VolumeUnit>(1.0,    VolumeUnit.Litre));
    }
}