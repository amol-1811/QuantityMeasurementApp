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

    public static void DemonstrateFeetEquality()
    {
        Feet f1 = new(1.0);
        Feet f2 = new(1.0);
        Feet f3 = new(2.0);

        Console.WriteLine("--- Feet Equality ---");
        Console.WriteLine($"Comparing {f1} and {f2}: {f1.Equals(f2)}");
        Console.WriteLine($"Comparing {f1} and {f3}: {f1.Equals(f3)}");   
        Console.WriteLine($"Comparing {f1} with null:   {f1.Equals(null)}");  
        Console.WriteLine($"Comparing {f1} with itself: {f1.Equals(f1)}");   
    }

    public static void DemonstrateInchesEquality()
    {
        Inches i1 = new(1.0);
        Inches i2 = new(1.0);
        Inches i3 = new(2.0);

        Console.WriteLine("\n--- Inches Equality ---");
        Console.WriteLine($"Comparing {i1} and {i2}: {i1.Equals(i2)}");       
        Console.WriteLine($"Comparing {i1} and {i3}: {i1.Equals(i3)}");       
        Console.WriteLine($"Comparing {i1} with null:   {i1.Equals(null)}");
        Console.WriteLine($"Comparing {i1} with itself: {i1.Equals(i1)}");   
    }

    public static void Main(string[] args)
    {
        DemonstrateFeetEquality();
        DemonstrateInchesEquality();
    }
}