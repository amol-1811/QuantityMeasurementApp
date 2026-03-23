using NUnit.Framework;
using QuantityMeasurementApp;

namespace QuantityMeasurementApp.Tests
{
    /// <summary>
    /// UC3 Test Suite – Generic Quantity&lt;LengthUnit&gt; class.
    /// Validates the DRY + SOLID redesign:
    ///   same-unit equality, cross-unit equality, null safety,
    ///   invalid-unit rejection, and the equality contract properties.
    /// </summary>
    [TestFixture]
    public class QuantityLengthTests
    {
        // IUnitConverter injected once (Dependency Inversion Principle)
        private static readonly IUnitConverter<LengthUnit> Converter = new LengthUnitConverter();

        // ── Same-Unit Equality ────────────────────────────────────────────────

        [Test]
        public void testEquality_FeetToFeet_SameValue()
        {
            var q1 = new Quantity<LengthUnit>(1.0, LengthUnit.Feet, Converter);
            var q2 = new Quantity<LengthUnit>(1.0, LengthUnit.Feet, Converter);

            Assert.That(q1.Equals(q2), Is.True,
                "Quantity(1.0, Feet) should equal Quantity(1.0, Feet).");
        }

        [Test]
        public void testEquality_InchToInch_SameValue()
        {
            var q1 = new Quantity<LengthUnit>(1.0, LengthUnit.Inch, Converter);
            var q2 = new Quantity<LengthUnit>(1.0, LengthUnit.Inch, Converter);

            Assert.That(q1.Equals(q2), Is.True,
                "Quantity(1.0, Inch) should equal Quantity(1.0, Inch).");
        }

        // ── Cross-Unit Equality ───────────────────────────────────────────────

        [Test]
        public void testEquality_FeetToInch_EquivalentValue()
        {
            // 1 foot = 12 inches
            var q1 = new Quantity<LengthUnit>(1.0,  LengthUnit.Feet, Converter);
            var q2 = new Quantity<LengthUnit>(12.0, LengthUnit.Inch, Converter);

            Assert.That(q1.Equals(q2), Is.True,
                "Quantity(1.0, Feet) should equal Quantity(12.0, Inch).");
        }

        [Test]
        public void testEquality_InchToFeet_EquivalentValue()
        {
            // Symmetry: 12 inches = 1 foot
            var q1 = new Quantity<LengthUnit>(12.0, LengthUnit.Inch, Converter);
            var q2 = new Quantity<LengthUnit>(1.0,  LengthUnit.Feet, Converter);

            Assert.That(q1.Equals(q2), Is.True,
                "Quantity(12.0, Inch) should equal Quantity(1.0, Feet) — symmetry check.");
        }

        // ── Inequality ────────────────────────────────────────────────────────

        [Test]
        public void testEquality_FeetToFeet_DifferentValue()
        {
            var q1 = new Quantity<LengthUnit>(1.0, LengthUnit.Feet, Converter);
            var q2 = new Quantity<LengthUnit>(2.0, LengthUnit.Feet, Converter);

            Assert.That(q1.Equals(q2), Is.False,
                "Quantity(1.0, Feet) should NOT equal Quantity(2.0, Feet).");
        }

        [Test]
        public void testEquality_InchToInch_DifferentValue()
        {
            var q1 = new Quantity<LengthUnit>(1.0, LengthUnit.Inch, Converter);
            var q2 = new Quantity<LengthUnit>(2.0, LengthUnit.Inch, Converter);

            Assert.That(q1.Equals(q2), Is.False,
                "Quantity(1.0, Inch) should NOT equal Quantity(2.0, Inch).");
        }

        // ── Invalid / Null Unit ───────────────────────────────────────────────

        [Test]
        public void testEquality_InvalidUnit()
        {
            // Cast an undefined integer to LengthUnit to simulate an invalid unit.
            // The constructor must reject it via IUnitConverter.IsValidUnit().
            LengthUnit invalidUnit = (LengthUnit)99;

            Assert.Throws<ArgumentException>(() =>
            {
                _ = new Quantity<LengthUnit>(1.0, invalidUnit, Converter);
            }, "Constructor must throw ArgumentException for an unsupported LengthUnit value.");
        }

        [Test]
        public void testEquality_NullUnit()
        {
            var q1 = new Quantity<LengthUnit>(1.0, LengthUnit.Feet, Converter);

            Assert.That(q1.Equals((Quantity<LengthUnit>?)null), Is.False,
                "Equals(null) must return false (null safety).");
        }

        // ── Equality Contract ─────────────────────────────────────────────────

        [Test]
        public void testEquality_SameReference()
        {
            var q1 = new Quantity<LengthUnit>(5.0, LengthUnit.Feet, Converter);

            Assert.That(q1.Equals(q1), Is.True,
                "A Quantity must equal itself — reflexive property.");
        }

        [Test]
        public void testEquality_NullComparison()
        {
            var q1 = new Quantity<LengthUnit>(1.0, LengthUnit.Feet, Converter);

            // Test the object overload to cover the override path
            Assert.That(q1.Equals((object?)null), Is.False,
                "Equals((object)null) must return false — null safety.");
        }
    }
}
