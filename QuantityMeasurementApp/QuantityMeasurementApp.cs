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
        Console.WriteLine($"Comparing [{length1}] and [{length2}]: {result}");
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

    public static void Main(string[] args)
    {
        Console.WriteLine("--- Feet to Inches ---");
        LengthComparison(1.0,  LengthUnit.Feet,        12.0,     LengthUnit.Inches);   // true
        LengthComparison(1.0,  LengthUnit.Feet,        13.0,     LengthUnit.Inches);      // false

        Console.WriteLine("\n--- Yards to Inches ---");
        LengthComparison(1.0,  LengthUnit.Yards,       36.0,     LengthUnit.Inches);      // true
        LengthComparison(1.0,  LengthUnit.Yards,       12.0,     LengthUnit.Inches);  // false

        Console.WriteLine("\n--- Yards to Feet ---");
        LengthComparison(1.0,  LengthUnit.Yards,       3.0,      LengthUnit.Feet);     // true
        LengthComparison(3.0,  LengthUnit.Feet,        1.0,      LengthUnit.Yards);       // true

        Console.WriteLine("\n--- Centimeters to Inches ---");
        LengthComparison(1.0,   LengthUnit.Centimeters, 0.393701, LengthUnit.Inches);    // true
        LengthComparison(100.0, LengthUnit.Centimeters, 39.3701,  LengthUnit.Inches);     // true

        Console.WriteLine("\n--- Centimeters to Feet ---");
        LengthComparison(30.48, LengthUnit.Centimeters, 1.0,      LengthUnit.Feet);       // true
        LengthComparison(1.0,   LengthUnit.Centimeters, 1.0,      LengthUnit.Feet);       // false
    }
}