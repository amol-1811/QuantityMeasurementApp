namespace QuantityMeasurementApp.Models;

public delegate bool SupportsArithmeticDelegate();

public interface IMeasurable
{
    double GetConversionFactor();
    double ConvertToBaseUnit(double value);
    double ConvertFromBaseUnit(double baseValue);
    static SupportsArithmeticDelegate DefaultSupportsArithmetic { get; } = () => true;
    bool SupportsArithmetic() => true;
    void ValidateOperationSupport(string operation) { }  // default no-op
}