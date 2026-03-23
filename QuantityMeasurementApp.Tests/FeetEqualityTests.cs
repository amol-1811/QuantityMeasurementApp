using NUnit.Framework;
using QuantityMeasurementApp;

namespace QuantityMeasurementApp.Tests
{
    /// <summary>
    /// UC1 &amp; UC2 – Refactored to use the generic Quantity&lt;LengthUnit&gt; class.
    /// All original test scenarios are preserved; only the API has changed from
    /// the duplicated Feet / Inches classes to the single generic Quantity&lt;TUnit&gt;.
    /// </summary>
    [TestFixture]
    public class FeetEqualityTests
    {
        // Shared converter – injected into every Quantity (Dependency Inversion)
        private static readonly IUnitConverter<LengthUnit> Converter = new LengthUnitConverter();

        // ── UC1: Feet equality ────────────────────────────────────────────────

        [Test]
        public void GivenTwoFeetWithSameValue()
        {
            var q1 = new Quantity<LengthUnit>(1.0, LengthUnit.Feet, Converter);
            var q2 = new Quantity<LengthUnit>(1.0, LengthUnit.Feet, Converter);

            Assert.That(q1.Equals(q2), Is.True,
                "Two Quantity<LengthUnit> in Feet with the same value (1.0) should be equal.");
        }

        [Test]
        public void GivenTwoFeetWithDifferentValues()
        {
            var q1 = new Quantity<LengthUnit>(1.0, LengthUnit.Feet, Converter);
            var q2 = new Quantity<LengthUnit>(2.0, LengthUnit.Feet, Converter);

            Assert.That(q1.Equals(q2), Is.False,
                "Quantity<LengthUnit>(1.0 Feet) should NOT equal Quantity<LengthUnit>(2.0 Feet).");
        }

        [Test]
        public void GivenFeetObjectAndNull()
        {
            var q1 = new Quantity<LengthUnit>(1.0, LengthUnit.Feet, Converter);

            Assert.That(q1.Equals(null), Is.False,
                "A Quantity<LengthUnit> object should never be equal to null.");
        }

        [Test]
        public void GivenFeetObjectAndDifferentClass()
        {
            var q1 = new Quantity<LengthUnit>(1.0, LengthUnit.Feet, Converter);
            string notAQuantity = "1.0";

            Assert.That(q1.Equals(notAQuantity), Is.False,
                "A Quantity<LengthUnit> should not be equal to a non-Quantity type.");
        }

        [Test]
        public void GivenSameFeetReference_WhenCompared_ThenShouldBeEqual()
        {
            var q1 = new Quantity<LengthUnit>(1.0, LengthUnit.Feet, Converter);

            Assert.That(q1.Equals(q1), Is.True,
                "A Quantity must be equal to itself (reflexive property).");
        }

        [Test]
        public void GivenTwoEqualFeet_WhenComparedSymmetrically_ThenBothShouldBeEqual()
        {
            var q1 = new Quantity<LengthUnit>(3.0, LengthUnit.Feet, Converter);
            var q2 = new Quantity<LengthUnit>(3.0, LengthUnit.Feet, Converter);

            Assert.That(q1.Equals(q2), Is.True);
            Assert.That(q2.Equals(q1), Is.True);
        }

        [Test]
        public void GivenThreeEqualFeet_WhenComparedTransitively_ThenAllShouldBeEqual()
        {
            var qA = new Quantity<LengthUnit>(5.0, LengthUnit.Feet, Converter);
            var qB = new Quantity<LengthUnit>(5.0, LengthUnit.Feet, Converter);
            var qC = new Quantity<LengthUnit>(5.0, LengthUnit.Feet, Converter);

            Assert.That(qA.Equals(qB), Is.True);
            Assert.That(qB.Equals(qC), Is.True);
            Assert.That(qA.Equals(qC), Is.True);
        }

        // ── UC2: Inches equality ──────────────────────────────────────────────

        [Test]
        public void GivenTwoInchesWithSameValue()
        {
            var q1 = new Quantity<LengthUnit>(1.0, LengthUnit.Inch, Converter);
            var q2 = new Quantity<LengthUnit>(1.0, LengthUnit.Inch, Converter);

            Assert.That(q1.Equals(q2), Is.True,
                "Two Quantity<LengthUnit> in Inch with the same value (1.0) should be equal.");
        }

        [Test]
        public void GivenTwoInchesWithDifferentValues()
        {
            var q1 = new Quantity<LengthUnit>(1.0, LengthUnit.Inch, Converter);
            var q2 = new Quantity<LengthUnit>(2.0, LengthUnit.Inch, Converter);

            Assert.That(q1.Equals(q2), Is.False,
                "Quantity<LengthUnit>(1.0 Inch) should NOT equal Quantity<LengthUnit>(2.0 Inch).");
        }

        [Test]
        public void GivenInchesObjectAndNull()
        {
            var q1 = new Quantity<LengthUnit>(1.0, LengthUnit.Inch, Converter);

            Assert.That(q1.Equals(null), Is.False,
                "A Quantity<LengthUnit> in Inch should never be equal to null.");
        }

        [Test]
        public void GivenInchesObjectAndDifferentClass()
        {
            var q1 = new Quantity<LengthUnit>(1.0, LengthUnit.Inch, Converter);
            string notAQuantity = "1.0";

            Assert.That(q1.Equals(notAQuantity), Is.False,
                "A Quantity<LengthUnit> should not be equal to a non-Quantity type.");
        }

        [Test]
        public void GivenSameInchesReference_WhenCompared_ThenShouldBeEqual()
        {
            var q1 = new Quantity<LengthUnit>(1.0, LengthUnit.Inch, Converter);

            Assert.That(q1.Equals(q1), Is.True,
                "A Quantity in Inch must be equal to itself (reflexive property).");
        }

        [Test]
        public void GivenFeetAndInchesWithSameNumericValue()
        {
            // 1.0 Feet → 1.0 base   ;   1.0 Inch → 0.0833 base  ∴ NOT equal
            var qFeet  = new Quantity<LengthUnit>(1.0, LengthUnit.Feet, Converter);
            var qInch  = new Quantity<LengthUnit>(1.0, LengthUnit.Inch, Converter);

            Assert.That(qFeet.Equals(qInch), Is.False,
                "A Quantity in Feet and a Quantity in Inch with the same numeric " +
                "value are NOT equal (different physical lengths).");
        }
    }
}
