namespace QuantityMeasurementApp.Models;

public abstract class Measurement<T> : IEquatable<T>
    where T : Measurement<T>
{
    protected readonly double _value;

    protected Measurement(double value)
    {
        _value = value;
    }

    public bool Equals(T? other)
    {
        if (other is null) return false;

        return _value.Equals(other._value);
    }

    public override bool Equals(object? obj) =>
        obj is T other && Equals(other);

    public override int GetHashCode() =>
        HashCode.Combine(_value, typeof(T).Name);

    public abstract override string ToString();
}