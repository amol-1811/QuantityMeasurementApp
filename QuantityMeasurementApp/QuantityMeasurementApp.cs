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

    

    public static void Main(string[] args)
    {
        Console.WriteLine("--- Generic Quantity<U> with IMeasurable  ---\n");

        Console.WriteLine("--- Length Equality ---");
        DemonstrateEquality(
            new Quantity<LengthUnit>(1.0,  LengthUnit.Feet),
            new Quantity<LengthUnit>(12.0, LengthUnit.Inches));
        DemonstrateEquality(
            new Quantity<LengthUnit>(1.0, LengthUnit.Yards),
            new Quantity<LengthUnit>(3.0, LengthUnit.Feet));

        Console.WriteLine("\n--- Length Conversion ---");
        DemonstrateConversion(
            new Quantity<LengthUnit>(1.0, LengthUnit.Feet), LengthUnit.Inches);
        DemonstrateConversion(
            new Quantity<LengthUnit>(1.0, LengthUnit.Yards), LengthUnit.Inches);

        Console.WriteLine("\n--- Length Addition ---");
        DemonstrateAddition(
            new Quantity<LengthUnit>(1.0,  LengthUnit.Feet),
            new Quantity<LengthUnit>(12.0, LengthUnit.Inches),
            LengthUnit.Feet);

        Console.WriteLine("\n--- Weight Equality ---");
        DemonstrateEquality(
            new Quantity<WeightUnit>(1.0,    WeightUnit.Kilogram),
            new Quantity<WeightUnit>(1000.0, WeightUnit.Gram));
        DemonstrateEquality(
            new Quantity<WeightUnit>(1.0, WeightUnit.Pound),
            new Quantity<WeightUnit>(453.592, WeightUnit.Gram));

        Console.WriteLine("\n--- Weight Conversion ---");
        DemonstrateConversion(
            new Quantity<WeightUnit>(1.0, WeightUnit.Kilogram), WeightUnit.Gram);

        Console.WriteLine("\n--- Weight Addition ---");
        DemonstrateAddition(
            new Quantity<WeightUnit>(1.0,    WeightUnit.Kilogram),
            new Quantity<WeightUnit>(1000.0, WeightUnit.Gram),
            WeightUnit.Kilogram);
        DemonstrateAddition(
            new Quantity<WeightUnit>(1.0,    WeightUnit.Kilogram),
            new Quantity<WeightUnit>(2.20462, WeightUnit.Pound),
            WeightUnit.Kilogram);

        Console.WriteLine("\n--- Volume Equality ---");
        DemonstrateEquality(
            new Quantity<VolumeUnit>(1.0,    VolumeUnit.Litre),
            new Quantity<VolumeUnit>(1000.0, VolumeUnit.Millilitre));
        DemonstrateEquality(
            new Quantity<VolumeUnit>(1.0,     VolumeUnit.Gallon),
            new Quantity<VolumeUnit>(3.78541, VolumeUnit.Litre));

        Console.WriteLine("\n--- Volume Conversion ---");
        DemonstrateConversion(
            new Quantity<VolumeUnit>(1.0, VolumeUnit.Litre), VolumeUnit.Millilitre);
        DemonstrateConversion(
            new Quantity<VolumeUnit>(1.0, VolumeUnit.Gallon), VolumeUnit.Litre);

        Console.WriteLine("\n--- Volume Addition ---");
        DemonstrateAddition(
            new Quantity<VolumeUnit>(1.0,    VolumeUnit.Litre),
            new Quantity<VolumeUnit>(1000.0, VolumeUnit.Millilitre),
            VolumeUnit.Litre);
        DemonstrateAddition(
            new Quantity<VolumeUnit>(1.0,     VolumeUnit.Gallon),
            new Quantity<VolumeUnit>(3.78541, VolumeUnit.Litre),
            VolumeUnit.Gallon);
    }
}