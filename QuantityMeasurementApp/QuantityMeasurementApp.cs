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
        Console.WriteLine("--- Temperature with Selective Arithmetic  ---\n");

        Console.WriteLine("--- Temperature Equality ---");
        DemonstrateEquality(
            new Quantity<TemperatureUnit>(0.0,  TemperatureUnit.Celsius),
            new Quantity<TemperatureUnit>(32.0, TemperatureUnit.Fahrenheit));
        DemonstrateEquality(
            new Quantity<TemperatureUnit>(100.0, TemperatureUnit.Celsius),
            new Quantity<TemperatureUnit>(212.0, TemperatureUnit.Fahrenheit));

        Console.WriteLine("\n--- Temperature Conversion ---");
        DemonstrateConversion(
            new Quantity<TemperatureUnit>(100.0, TemperatureUnit.Celsius),
            TemperatureUnit.Fahrenheit);
        DemonstrateConversion(
            new Quantity<TemperatureUnit>(32.0, TemperatureUnit.Fahrenheit),
            TemperatureUnit.Celsius);
        DemonstrateConversion(
            new Quantity<TemperatureUnit>(0.0, TemperatureUnit.Celsius),
            TemperatureUnit.Kelvin);

        Console.WriteLine("\n--- Temperature Unsupported Operations (graceful error) ---");
        try
        {
            var celsius = new Quantity<TemperatureUnit>(100.0, TemperatureUnit.Celsius);
            celsius.Add(new Quantity<TemperatureUnit>(50.0, TemperatureUnit.Celsius));
        }
        catch (NotSupportedException e)
        {
            Console.WriteLine($"Cannot add absolute temperatures: {e.Message}");
        }

        try
        {
            var celsius = new Quantity<TemperatureUnit>(100.0, TemperatureUnit.Celsius);
            celsius.Divide(new Quantity<TemperatureUnit>(50.0, TemperatureUnit.Celsius));
        }
        catch (NotSupportedException e)
        {
            Console.WriteLine($"Cannot divide absolute temperatures: {e.Message}");
        }
    }
}