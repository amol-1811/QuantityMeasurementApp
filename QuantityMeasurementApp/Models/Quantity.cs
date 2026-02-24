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

    public Quantity<U> Add(Quantity<U> other)
    {
        ArgumentNullException.ThrowIfNull(other, nameof(other));
        return AddAndConvert(other, _unit);
    }
    public Quantity<U> Add(Quantity<U> other, U targetUnit)
    {
        ArgumentNullException.ThrowIfNull(other,      nameof(other));
        ArgumentNullException.ThrowIfNull(targetUnit, nameof(targetUnit));
        return AddAndConvert(other, targetUnit);
    }

    private Quantity<U> AddAndConvert(Quantity<U> other, U targetUnit)
    {
        double thisInBase  = ConvertToBaseUnit();
        double otherInBase = other.ConvertToBaseUnit();
        double sumInBase   = thisInBase + otherInBase;
        double resultValue = targetUnit.ConvertFromBaseUnit(sumInBase);
        return new Quantity<U>(resultValue, targetUnit);
    }

    public Quantity<U> Subtract(Quantity<U> other)
    {
        ArgumentNullException.ThrowIfNull(other, nameof(other));
        return SubtractAndConvert(other, _unit);
    }

    public Quantity<U> Subtract(Quantity<U> other, U targetUnit)
    {
        ArgumentNullException.ThrowIfNull(other,      nameof(other));
        ArgumentNullException.ThrowIfNull(targetUnit, nameof(targetUnit));
        return SubtractAndConvert(other, targetUnit);
    }

    private Quantity<U> SubtractAndConvert(Quantity<U> other, U targetUnit)
    {
        if (_unit.GetType() != other._unit.GetType())
            throw new ArgumentException(
                $"Cannot subtract quantities of different categories: " +
                $"{_unit.GetType().Name} and {other._unit.GetType().Name}.");

        double thisInBase  = ConvertToBaseUnit();
        double otherInBase = other.ConvertToBaseUnit();
        double diffInBase  = thisInBase - otherInBase;
        double resultValue = targetUnit.ConvertFromBaseUnit(diffInBase);
        return new Quantity<U>(resultValue, targetUnit);
    }

    public double Divide(Quantity<U> other)
    {
        ArgumentNullException.ThrowIfNull(other, nameof(other));

        if (_unit.GetType() != other._unit.GetType())
            throw new ArgumentException(
                $"Cannot divide quantities of different categories: " +
                $"{_unit.GetType().Name} and {other._unit.GetType().Name}.");

        double divisorInBase = other.ConvertToBaseUnit();

        if (Math.Abs(divisorInBase) < 1e-12)
            throw new ArithmeticException(
                "Division by zero: the divisor quantity has a zero base value.");

        double thisInBase = ConvertToBaseUnit();
        return thisInBase / divisorInBase;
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