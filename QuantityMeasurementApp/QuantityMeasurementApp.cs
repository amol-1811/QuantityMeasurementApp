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

    public static void Main(string[] args)
    {
        Console.WriteLine("--- Unit-to-Unit Conversion ---\n");

        // Overload 1: raw value conversions
        Console.WriteLine("Feet to Inches:");
        LengthConversion(1.0, LengthUnit.Feet,   LengthUnit.Inches);  // get 12.0
        LengthConversion(3.0, LengthUnit.Feet,   LengthUnit.Inches);  // 36.0

        Console.WriteLine("\nYards to Inches:");
        LengthConversion(1.0, LengthUnit.Yards,  LengthUnit.Inches);  // 36.0
        LengthConversion(2.0, LengthUnit.Yards,  LengthUnit.Inches);  // 72.0

        Console.WriteLine("\nYards to Feet:");
        LengthConversion(3.0, LengthUnit.Yards,  LengthUnit.Feet);    // 9.0
        LengthConversion(6.0, LengthUnit.Feet,   LengthUnit.Yards);   // 2.0

        Console.WriteLine("\nCentimeters to Inches:");
        LengthConversion(1.0,   LengthUnit.Centimeters, LengthUnit.Inches); // 0.39
        LengthConversion(100.0, LengthUnit.Centimeters, LengthUnit.Inches); // 39.37

        Console.WriteLine("\nCentimeters to Feet:");
        LengthConversion(30.48, LengthUnit.Centimeters, LengthUnit.Feet);   // 1.0

        Console.WriteLine("\nOverload 2: existing Length instance:");
        Length lengthInYards = new(2.0, LengthUnit.Yards);
        LengthConversion(lengthInYards, LengthUnit.Inches);  // 72.0
        LengthConversion(lengthInYards, LengthUnit.Feet);    // 6.0

        Console.WriteLine("\nstatic convert() API:");
        Console.WriteLine($"Convert(1.0, Feet, Inches)   = {Length.Convert(1.0,  LengthUnit.Feet,   LengthUnit.Inches)}");
        Console.WriteLine($"Convert(36.0, Inches, Yards) = {Length.Convert(36.0, LengthUnit.Inches, LengthUnit.Yards)}");
        Console.WriteLine($"Convert(0.0, Feet, Inches)   = {Length.Convert(0.0,  LengthUnit.Feet,   LengthUnit.Inches)}");
        Console.WriteLine($"Convert(-1.0, Feet, Inches)  = {Length.Convert(-1.0, LengthUnit.Feet,   LengthUnit.Inches)}");
    }
}