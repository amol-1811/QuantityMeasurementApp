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

    public static bool LengthEquality(Length length1, Length length2)
    {
        bool result = length1.Equals(length2);
        Console.WriteLine($"[{length1}] == [{length2}] → {result}");
        return result;
    }

    public static bool WeightEquality(Weight weight1, Weight weight2)
    {
        bool result = weight1.Equals(weight2);
        Console.WriteLine($"[{weight1}] == [{weight2}] → {result}");
        return result;
    }

    public static bool LengthComparison(
        double value1, LengthUnit unit1,
        double value2, LengthUnit unit2)
    {
        Length length1 = new(value1, unit1);
        Length length2 = new(value2, unit2);
        return LengthEquality(length1, length2);
    }

    public static bool WeightComparison(
        double value1, WeightUnit unit1,
        double value2, WeightUnit unit2)
    {
        Weight weight1 = new(value1, unit1);
        Weight weight2 = new(value2, unit2);
        return WeightEquality(weight1, weight2);
    }

    //method overloading 
    public static Length LengthConversion(
        double value, LengthUnit fromUnit, LengthUnit toUnit)
    {
        Length source = new(value, fromUnit);
        Length converted = source.ConvertTo(toUnit);
        Console.WriteLine($"Converting [{source}] → [{converted}]");
        return converted;
    }

    public static Weight WeightConversion(
        double value, WeightUnit fromUnit, WeightUnit toUnit)
    {
        Weight source = new(value, fromUnit);
        Weight converted = source.ConvertTo(toUnit);
        Console.WriteLine($"Converting [{source}] → [{converted}]");
        return converted;
    }

    public static Length LengthConversion(Length length, LengthUnit toUnit)
    {
        Length converted = length.ConvertTo(toUnit);
        Console.WriteLine($"Converting [{length}] → [{converted}]");
        return converted;
    }

    public static Weight WeightConversion(Weight weight, WeightUnit toUnit)
    {
        Weight converted = weight.ConvertTo(toUnit);
        Console.WriteLine($"Converting [{weight}] → [{converted}]");
        return converted;
    }

    //demonstrating addition of two lengths
    public static Length LengthAddition(Length length1, Length length2)
    {
        Length result = length1.Add(length2);
        Console.WriteLine($"Adding [{length1}] + [{length2}] → [{result}]");
        return result;
    }

    public static Weight WeightAddition(Weight weight1, Weight weight2)
    {
        Weight result = weight1.Add(weight2);
        Console.WriteLine($"Adding [{weight1}] + [{weight2}] → [{result}]");
        return result;
    }

    // demonstrating addition of two lengths with explicit target unit
    public static Length LengthAddition(
    Length length1, Length length2, LengthUnit targetUnit)
    {
        Length result = length1.Add(length2, targetUnit);
        Console.WriteLine(
            $"Adding [{length1}] + [{length2}] in {targetUnit} → [{result}]");
        return result;
    }

    public static Weight WeightAddition(
    Weight weight1, Weight weight2, WeightUnit targetUnit)
    {
        Weight result = weight1.Add(weight2, targetUnit);
        Console.WriteLine(
            $"Adding [{weight1}] + [{weight2}] in {targetUnit} → [{result}]");
        return result;
    }

    public static void Main(string[] args)
    {
        Console.WriteLine("--- Weight Measurement  ---\n");

        Console.WriteLine("--- Weight Equality ---");
        WeightEquality(new(1.0,    WeightUnit.Kilogram), new(1000.0, WeightUnit.Gram));
        WeightEquality(new(1.0,    WeightUnit.Pound),    new(453.592, WeightUnit.Gram));
        WeightEquality(new(500.0,  WeightUnit.Gram),     new(0.5,    WeightUnit.Kilogram));
        WeightEquality(new(1.0,    WeightUnit.Kilogram), new(2.0,    WeightUnit.Kilogram));

        Console.WriteLine("\n--- Weight Conversion ---");
        WeightConversion(1.0,   WeightUnit.Kilogram, WeightUnit.Gram);
        WeightConversion(2.0,   WeightUnit.Pound,    WeightUnit.Kilogram);
        WeightConversion(500.0, WeightUnit.Gram,     WeightUnit.Pound);

        Console.WriteLine("\n--- Weight Addition (implicit unit) ---");
        WeightAddition(new(1.0,   WeightUnit.Kilogram), new(2.0,    WeightUnit.Kilogram));
        WeightAddition(new(1.0,   WeightUnit.Kilogram), new(1000.0, WeightUnit.Gram));
        WeightAddition(new(500.0, WeightUnit.Gram),     new(0.5,    WeightUnit.Kilogram));

        Console.WriteLine("\n--- Weight Addition (explicit target unit) ---");
        WeightAddition(new(1.0, WeightUnit.Kilogram), new(1000.0, WeightUnit.Gram), WeightUnit.Gram);
        WeightAddition(new(2.0, WeightUnit.Kilogram), new(4.0,    WeightUnit.Pound), WeightUnit.Kilogram);

        Console.WriteLine("\n--- Backward Compatibility: Length (UC8) ---");
        LengthEquality(new(1.0, LengthUnit.Feet), new(12.0, LengthUnit.Inches));
        LengthAddition(new(1.0, LengthUnit.Feet), new(12.0, LengthUnit.Inches), LengthUnit.Yards);
    }
}