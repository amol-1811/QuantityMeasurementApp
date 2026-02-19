using System;

namespace QuantityMeasurementApp
{
    public class QuantityMeasurementApp
    {
        public class Feet : IEquatable<Feet>
        {
            private readonly double _value;

            public Feet(double value)
            {
                _value = value;
            }

            public bool Equals(Feet? other)
            {
                if (other is null) return false;

                return _value.CompareTo(other._value) == 0;
            }

            public override bool Equals(object? obj)
            {
                if (obj is Feet other)
                    return Equals(other);

                return false;
            }

            public override int GetHashCode()
            {
                return _value.GetHashCode();
            }

            public override string ToString()
            {
                return $"{_value} ft";
            }
        }

        public static void Main(string[] args)
        {
            Feet feet1 = new Feet(1.0);
            Feet feet2 = new Feet(1.0);
            Feet feet3 = new Feet(2.0);

            Console.WriteLine($"Comparing {feet1} and {feet2}: {feet1.Equals(feet2)}");
            Console.WriteLine($"Comparing {feet1} and {feet3}: {feet1.Equals(feet3)}");
            Console.WriteLine($"Comparing {feet1} with null: {feet1.Equals(null)}");
            Console.WriteLine($"Comparing {feet1} with itself: {feet1.Equals(feet1)}");
        }
    }
}
