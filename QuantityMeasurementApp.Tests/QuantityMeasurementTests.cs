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

        //feet euality tests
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
            Feet feet1 = new Feet(3.0);
            Feet feet2 = new Feet(3.0);

            bool result1 = feet1.Equals(feet2);
            bool result2 = feet2.Equals(feet1);

            Assert.That(result1, Is.True);
            Assert.That(result2, Is.True);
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

            Assert.That(feetA.Equals(feetB), Is.True);
            Assert.That(feetB.Equals(feetC), Is.True);
            Assert.That(feetA.Equals(feetC), Is.True);
        }

        // inches equality tests

        [Test]
        public void GivenTwoInchesWithSameValue()
        {
            Inches inches1 = new Inches(1.0);
            Inches inches2 = new Inches(1.0);

            bool result = inches1.Equals(inches2);

            Assert.That(result, Is.True, "Two Inches objects with the same value (1.0 in) should be equal.");
        }

        [Test]
        public void GivenTwoInchesWithDifferentValues()
        {
            Inches inches1 = new Inches(1.0);
            Inches inches2 = new Inches(2.0);

            bool result = inches1.Equals(inches2);

            Assert.That(result, Is.False, "Two Inches objects with different values should not be equal.");
        }

        [Test]
        public void GivenInchesObjectAndNull()
        {
            Inches inches1 = new Inches(1.0);

            bool result = inches1.Equals(null);

            Assert.That(result, Is.False, "An Inches object should never be equal to null.");
        }

        [Test]
        public void GivenInchesObjectAndDifferentClass()
        {
            Inches inches1 = new Inches(1.0);
            string nonNumericInput = "1.0";

            bool result = inches1.Equals(nonNumericInput);

            Assert.That(result, Is.False, "An Inches object should not be equal to a non-Inches object.");
        }

        [Test]
        public void GivenSameInchesReference_WhenCompared_ThenShouldBeEqual()
        {
            Inches inches1 = new Inches(1.0);

            bool result = inches1.Equals(inches1);

            Assert.That(result, Is.True);
        }

        [Test]
        public void GivenFeetAndInchesWithSameNumericValue()
        {
            Feet feet = new Feet(1.0);
            Inches inches = new Inches(1.0);

            bool result = feet.Equals(inches);

            Assert.That(result, Is.False, "Feet and Inches should not be equal even if numeric value is same.");
        }
    }
}
