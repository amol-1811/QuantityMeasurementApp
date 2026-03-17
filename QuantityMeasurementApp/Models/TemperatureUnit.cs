namespace QuantityMeasurementApp.Models;

public sealed class TemperatureUnit : IMeasurable
{
    public static readonly TemperatureUnit Celsius    = new("Celsius",    isFahrenheit: false, isKelvin: false);
    public static readonly TemperatureUnit Fahrenheit = new("Fahrenheit", isFahrenheit: true,  isKelvin: false);
    public static readonly TemperatureUnit Kelvin     = new("Kelvin",     isFahrenheit: false, isKelvin: true );

    private static readonly Func<double, double> FahrenheitToCelsius =
        fahrenheit => (fahrenheit - 32.0) * 5.0 / 9.0;

    private static readonly Func<double, double> CelsiusToCelsius =
        celsius => celsius;

    private static readonly Func<double, double> KelvinToCelsius =
        kelvin => kelvin - 273.15;

    private static readonly SupportsArithmeticDelegate TemperatureSupportsArithmetic = () => false;

    private readonly string             _name;
    private readonly bool               _isFahrenheit;
    private readonly bool               _isKelvin;

    private readonly Func<double, double> _conversionToCelsius;

    private TemperatureUnit(string name, bool isFahrenheit, bool isKelvin)
    {
        _name          = name;
        _isFahrenheit  = isFahrenheit;
        _isKelvin      = isKelvin;

        // Assign the appropriate lambda based on unit type
        _conversionToCelsius = isFahrenheit ? FahrenheitToCelsius
                             : isKelvin     ? KelvinToCelsius
                             :                CelsiusToCelsius;
    }

    public double GetConversionFactor() => 1.0;

    public double ConvertToBaseUnit(double value) =>
        _conversionToCelsius(value);

    public double ConvertFromBaseUnit(double baseValue)
    {
        if (_isFahrenheit) return baseValue * 9.0 / 5.0 + 32.0;
        if (_isKelvin)     return baseValue + 273.15;
        return baseValue; // Celsius → Celsius
    }

    public bool SupportsArithmetic() =>
        TemperatureSupportsArithmetic();

    public void ValidateOperationSupport(string operation)
    {
        if (!TemperatureSupportsArithmetic())
            throw new NotSupportedException(
                $"{_name} does not support {operation} operations. " +
                $"Adding or dividing absolute temperatures is physically meaningless. " +
                $"Use temperature differences for relative arithmetic.");
    }

    public double ConvertTo(double value, TemperatureUnit targetUnit)
    {
        double celsius = ConvertToBaseUnit(value);
        return targetUnit.ConvertFromBaseUnit(celsius);
    }

    public override string ToString() => _name;
}