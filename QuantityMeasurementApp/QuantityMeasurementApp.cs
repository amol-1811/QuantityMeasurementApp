using System;
using System.Collections.Generic;

namespace QuantityMeasurementApp
{
    // ─────────────────────────────────────────────────────────────────────────────
    // UC3 – DRY + SOLID + Generic redesign
    //
    // SOLID applied:
    //   S – Each type has ONE responsibility (enum = units, converter = maths,
    //         Quantity = value-object, App = entry-point)
    //   O – Add a new unit by extending the Dictionary; no class modification needed
    //   L – Quantity<TUnit> properly fulfils IEquatable contract
    //   I – IUnitConverter<TUnit> is a lean, focused interface
    //   D – Quantity<TUnit> depends on IUnitConverter abstraction, not concrete class
    //
    // DRY applied:
    //   The old duplicated Feet and Inches classes are gone.
    //   One generic Quantity<TUnit> class handles every unit type.
    // ─────────────────────────────────────────────────────────────────────────────

    // ── Step 1 : LengthUnit Enum ──────────────────────────────────────────────
    /// <summary>
    /// Supported length units. New members can be added here;
    /// the only other change required is a matching entry in
    /// <see cref="LengthUnitConverter.ConversionFactors"/>.
    /// </summary>
    public enum LengthUnit
    {
        Feet,
        Inch
    }

    // ── IUnitConverter<TUnit> Interface  (Dependency-Inversion) ──────────────
    /// <summary>
    /// Abstraction that converts a <typeparamref name="TUnit"/> measurement
    /// to the canonical base unit value.
    /// <para>
    /// Quantity&lt;TUnit&gt; depends on this interface, never on a concrete class.
    /// </para>
    /// </summary>
    public interface IUnitConverter<TUnit> where TUnit : struct, Enum
    {
        /// <summary>Returns true when <paramref name="unit"/> is registered.</summary>
        bool IsValidUnit(TUnit unit);

        /// <summary>
        /// Converts <paramref name="value"/> in <paramref name="unit"/>
        /// to the base unit value.
        /// </summary>
        double ToBaseUnit(double value, TUnit unit);
    }

    // ── LengthUnitConverter  (Single-Responsibility + Open-Closed) ───────────
    /// <summary>
    /// Concrete converter for <see cref="LengthUnit"/>.
    /// Base unit: <b>feet</b> (conversion factor = 1.0).
    ///
    /// Open/Closed: to support a new unit (e.g. Yard) just add one dictionary
    /// entry — no existing code changes required.
    /// </summary>
    public class LengthUnitConverter : IUnitConverter<LengthUnit>
    {
        // Conversion factors: how many feet equals 1 of each unit?
        private static readonly Dictionary<LengthUnit, double> ConversionFactors = new()
        {
            [LengthUnit.Feet] = 1.0,          // 1 foot  = 1.0 foot
            [LengthUnit.Inch] = 1.0 / 12.0    // 1 inch  = 1/12 foot
        };

        /// <inheritdoc/>
        public bool IsValidUnit(LengthUnit unit) => ConversionFactors.ContainsKey(unit);

        /// <inheritdoc/>
        public double ToBaseUnit(double value, LengthUnit unit)
        {
            if (!ConversionFactors.TryGetValue(unit, out double factor))
                throw new ArgumentException($"Unsupported unit: {unit}", nameof(unit));

            return value * factor;
        }
    }

    // ── Step 2 : Generic Quantity<TUnit> Class  (DRY + Generic + LSP) ────────
    /// <summary>
    /// A generic, immutable value-object representing any measurement.
    /// <para>
    /// <b>DRY</b>: this single class replaces the old duplicated
    /// <c>Feet</c> and <c>Inches</c> classes.
    /// </para>
    /// <para>
    /// <b>Generic</b>: the type parameter <typeparamref name="TUnit"/> (constrained
    /// to <c>struct, Enum</c>) makes the class reusable for length, weight,
    /// temperature, or any other measurable quantity.
    /// </para>
    /// <para>
    /// <b>Liskov</b>: correctly fulfils the <see cref="IEquatable{T}"/> contract
    /// — reflexive, symmetric, transitive, consistent, null-safe.
    /// </para>
    /// </summary>
    public class Quantity<TUnit> : IEquatable<Quantity<TUnit>>
        where TUnit : struct, Enum
    {
        private readonly double _value;
        private readonly TUnit _unit;
        private readonly IUnitConverter<TUnit> _converter;

        /// <summary>The raw numeric value.</summary>
        public double Value => _value;

        /// <summary>The unit of this measurement.</summary>
        public TUnit Unit => _unit;

        /// <summary>
        /// Initialises a new measurement.
        /// </summary>
        /// <param name="value">Numeric value (must be finite).</param>
        /// <param name="unit">Unit (must be a registered enum member).</param>
        /// <param name="converter">
        /// Converter that knows how to normalise this unit — injected via
        /// constructor (Dependency Inversion Principle).
        /// </param>
        /// <exception cref="ArgumentNullException">When converter is null.</exception>
        /// <exception cref="ArgumentException">
        /// When value is NaN / Infinity, or unit is not registered.
        /// </exception>
        public Quantity(double value, TUnit unit, IUnitConverter<TUnit> converter)
        {
            ArgumentNullException.ThrowIfNull(converter, nameof(converter));

            if (!converter.IsValidUnit(unit))
                throw new ArgumentException($"Unsupported unit: {unit}", nameof(unit));

            if (double.IsNaN(value) || double.IsInfinity(value))
                throw new ArgumentException("Value must be a finite number.", nameof(value));

            _value = value;
            _unit = unit;
            _converter = converter;
        }

        /// <summary>
        /// Returns the measurement normalised to the base unit (e.g. feet).
        /// This is the single conversion point — the DRY key.
        /// </summary>
        public double ToBaseUnit() => _converter.ToBaseUnit(_value, _unit);

        // ── IEquatable<Quantity<TUnit>> ──────────────────────────────────────

        /// <inheritdoc/>
        /// <remarks>
        /// Equality is value-based: both measurements are converted to the base
        /// unit before comparison (handles cross-unit equality, e.g. 1 ft == 12 in).
        /// </remarks>
        public bool Equals(Quantity<TUnit>? other)
        {
            if (other is null) return false;
            // Floating-point safe comparison
            return Math.Abs(ToBaseUnit() - other.ToBaseUnit()) < 1e-9;
        }

        /// <inheritdoc/>
        public override bool Equals(object? obj)
        {
            if (obj is Quantity<TUnit> other)
                return Equals(other);
            return false;
        }

        /// <inheritdoc/>
        public override int GetHashCode() => ToBaseUnit().GetHashCode();

        /// <inheritdoc/>
        public override string ToString() => $"{_value} {_unit}";
    }

    // ── Application Entry-Point ───────────────────────────────────────────────
    public class QuantityMeasurementApp
    {
        public static void Main(string[] args)
        {
            IUnitConverter<LengthUnit> converter = new LengthUnitConverter();

            var feetA = new Quantity<LengthUnit>(1.0, LengthUnit.Feet, converter);
            var feetB = new Quantity<LengthUnit>(1.0, LengthUnit.Feet, converter);
            var feetC = new Quantity<LengthUnit>(2.0, LengthUnit.Feet, converter);
            var inchA = new Quantity<LengthUnit>(12.0, LengthUnit.Inch, converter);
            var inchB = new Quantity<LengthUnit>(1.0,  LengthUnit.Inch, converter);

            Console.WriteLine("── UC3: Quantity<LengthUnit> equality demo ───────────────");
            Console.WriteLine($"  {feetA} == {feetB}  (same unit, same value)  → {feetA.Equals(feetB)}");
            Console.WriteLine($"  {feetA} == {feetC}  (same unit, diff value)  → {feetA.Equals(feetC)}");
            Console.WriteLine($"  {feetA} == {inchA}  (cross-unit equivalent)  → {feetA.Equals(inchA)}");
            Console.WriteLine($"  {feetA} == {inchB}  (cross-unit not equal)   → {feetA.Equals(inchB)}");
            Console.WriteLine($"  {feetA} == null                              → {feetA.Equals((Quantity<LengthUnit>?)null)}");
#pragma warning disable CS8602
            Console.WriteLine($"  {feetA}.Equals({feetA}) reflexive           → {feetA.Equals(feetA)}");
#pragma warning restore CS8602
        }
    }
}
