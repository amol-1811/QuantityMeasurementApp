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

    public static bool LengthComparison(
        double value1, LengthUnit unit1,
        double value2, LengthUnit unit2)
    {
        Length length1 = new(value1, unit1);
        Length length2 = new(value2, unit2);
        return LengthEquality(length1, length2);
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

    public static Length LengthConversion(Length length, LengthUnit toUnit)
    {
        Length converted = length.ConvertTo(toUnit);
        Console.WriteLine($"Converting [{length}] → [{converted}]");
        return converted;
    }

    //demonstrating addition of two lengths
    public static Length LengthAddition(Length length1, Length length2)
    {
        Length result = length1.Add(length2);
        Console.WriteLine($"Adding [{length1}] + [{length2}] → [{result}]");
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

    public static void Main(string[] args)
    {
        Console.WriteLine("--- Addition with Target Unit Specification ---\n");

        // UC6 backward compatible
        Console.WriteLine("--- UC6: Result in first operand's unit ---");
        LengthAddition(new(1.0, LengthUnit.Feet), new(12.0, LengthUnit.Inches));
        LengthAddition(new(12.0, LengthUnit.Inches), new(1.0, LengthUnit.Feet));

        // UC7: explicit target unit
        Console.WriteLine("\n--- UC7: Explicit target unit ---");
        LengthAddition(
            new(1.0, LengthUnit.Feet), new(12.0, LengthUnit.Inches), LengthUnit.Feet);
        LengthAddition(
            new(1.0, LengthUnit.Feet), new(12.0, LengthUnit.Inches), LengthUnit.Inches);
        LengthAddition(
            new(1.0, LengthUnit.Feet), new(12.0, LengthUnit.Inches), LengthUnit.Yards);
        LengthAddition(
            new(1.0, LengthUnit.Yards), new(3.0, LengthUnit.Feet), LengthUnit.Yards);
        LengthAddition(
            new(36.0, LengthUnit.Inches), new(1.0, LengthUnit.Yards), LengthUnit.Feet);
        LengthAddition(
            new(5.0, LengthUnit.Feet), new(0.0, LengthUnit.Inches), LengthUnit.Yards);
        LengthAddition(
            new(5.0, LengthUnit.Feet), new(-2.0, LengthUnit.Feet), LengthUnit.Inches);
    }
}