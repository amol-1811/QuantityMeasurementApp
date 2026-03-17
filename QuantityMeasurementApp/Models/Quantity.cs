namespace QuantityMeasurementApp.Models;

public class Quantity<U> where U : IMeasurable
{
    private readonly double _value;
    private readonly U      _unit;
    private const double Tolerance = 1e-4;

    public double Value => _value;
    public U Unit => _unit;

    public Quantity(double value, U unit)
    {
        ArgumentNullException.ThrowIfNull(unit, nameof(unit));
        if (!double.IsFinite(value))
            throw new ArgumentException(
                $"value must be a finite number. we got: {value}", nameof(value));
        _value = value;
        _unit  = unit;
    }
     private double ConvertToBaseUnit() =>
        _unit.ConvertToBaseUnit(_value);

    private bool Compare(Quantity<U> other) =>
        Math.Abs(ConvertToBaseUnit() - other.ConvertToBaseUnit()) < Tolerance;

    public Quantity<U> ConvertTo(U targetUnit)
    {
        ArgumentNullException.ThrowIfNull(targetUnit, nameof(targetUnit));
        double baseValue      = ConvertToBaseUnit();
        double convertedValue = targetUnit.ConvertFromBaseUnit(baseValue);
        return new Quantity<U>(convertedValue, targetUnit);
    }

    // arithmetic op enumeration for internal use in Compute
    private enum ArithmeticOperation { Add, Subtract, Divide }

    private static double Compute(
        ArithmeticOperation operation, double thisBase, double otherBase) =>
        operation switch
        {
            ArithmeticOperation.Add      => thisBase + otherBase,
            ArithmeticOperation.Subtract => thisBase - otherBase,
            ArithmeticOperation.Divide   => Math.Abs(otherBase) < 1e-12
                ? throw new ArithmeticException(
                    "Cannot divide by zero: the divisor quantity has a zero base value.")
                : thisBase / otherBase,
            _ => throw new ArgumentOutOfRangeException(
                nameof(operation), $"Unsupported operation: {operation}")
        };

    //centralized validation for all arithmetic operations
    private void ValidateArithmeticOperands(
        Quantity<U> other, U? targetUnit, bool targetUnitRequired)
    {
        if (other is null)
            throw new ArgumentNullException(nameof(other),
                "Arithmetic operand cannot be null.");
        if (_unit.GetType() != other._unit.GetType())
            throw new ArgumentException(
                $"Cannot perform arithmetic on different measurement categories: " +
                $"'{_unit.GetType().Name}' and '{other._unit.GetType().Name}'.");
                
        _unit.ValidateOperationSupport(typeof(U).Name);

        if (!double.IsFinite(_value))
            throw new ArgumentException(
                $"This quantity's value is not finite: {_value}");
        if (!double.IsFinite(other._value))
            throw new ArgumentException(
                $"Other quantity's value is not finite: {other._value}");
        if (targetUnitRequired && targetUnit is null)
            throw new ArgumentNullException(nameof(targetUnit),
                "Target unit cannot be null for this operation.");
    }

    //centralized method to perform the base arithmetic for Add, Subtract, and Divide
    private double PerformBaseArithmetic(
        Quantity<U> other, ArithmeticOperation operation)
    {
        double thisBase  = ConvertToBaseUnit();
        double otherBase = other.ConvertToBaseUnit();
        return Compute(operation, thisBase, otherBase);
    }

    //public arithmetic methods
    public Quantity<U> Add(Quantity<U> other)
    {
        ValidateArithmeticOperands(other, _unit, targetUnitRequired: true);
        double baseResult = PerformBaseArithmetic(other, ArithmeticOperation.Add);
        return new Quantity<U>(_unit.ConvertFromBaseUnit(baseResult), _unit);
    }

    public Quantity<U> Add(Quantity<U> other, U targetUnit)
    {
        ValidateArithmeticOperands(other, targetUnit, targetUnitRequired: true);
        double baseResult = PerformBaseArithmetic(other, ArithmeticOperation.Add);
        return new Quantity<U>(targetUnit.ConvertFromBaseUnit(baseResult), targetUnit);
    }

    public Quantity<U> Subtract(Quantity<U> other)
    {
        ValidateArithmeticOperands(other, _unit, targetUnitRequired: true);
        double baseResult = PerformBaseArithmetic(other, ArithmeticOperation.Subtract);
        return new Quantity<U>(_unit.ConvertFromBaseUnit(baseResult), _unit);
    }

    public Quantity<U> Subtract(Quantity<U> other, U targetUnit)
    {
        ValidateArithmeticOperands(other, targetUnit, targetUnitRequired: true);
        double baseResult = PerformBaseArithmetic(other, ArithmeticOperation.Subtract);
        return new Quantity<U>(targetUnit.ConvertFromBaseUnit(baseResult), targetUnit);
    }

    public double Divide(Quantity<U> other)
    {
        ValidateArithmeticOperands(other, default, targetUnitRequired: false);
        return PerformBaseArithmetic(other, ArithmeticOperation.Divide);
    }

    public override bool Equals(object? obj)
    {
        if (this == obj) return true;
        if (obj is not Quantity<U> other) return false;
        if (_unit.GetType() != other._unit.GetType()) return false;
        return Compare(other);
    }

    public override int GetHashCode() =>
        HashCode.Combine(Math.Round(ConvertToBaseUnit(), 9));

    public override string ToString() =>
        $"{_value} {_unit}";
}