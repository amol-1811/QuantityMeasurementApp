

using NUnit.Framework;
using QuantityMeasurementApp;
using static QuantityMeasurementApp.QuantityMeasurementApp;

namespace QuantityMeasurementApp.Tests
{
    [TestFixture]
    public class FeetEqualityTests
    {
        [Test]
        public void GivenTwoFeetWithSameValue()
        {
            Feet feet1 = new Feet(1.0);
            Feet feet2 = new Feet(1.0);

            bool result = feet1.Equals(feet2);

            Assert.That(result, Is.True, "Two Feet objects with the same value (1.0 ft) should be equal.");
        }

        [Test]
        public void GivenTwoFeetWithDifferentValues()
        {
            Feet feet1 = new Feet(1.0);
            Feet feet2 = new Feet(2.0);

            bool result = feet1.Equals(feet2);

            Assert.That(result, Is.False, "Two Feet objects with different values (1.0 ft vs 2.0 ft) should not be equal.");
        }

        [Test]
        public void GivenFeetObjectAndNull()
        {
            Feet feet1 = new Feet(1.0);

            bool result = feet1.Equals(null);

            Assert.That(result, Is.False, "A Feet object should never be equal to null.");
        }

        [Test]
        public void GivenFeetObjectAndDifferentClass()
        {
            Feet feet1 = new Feet(1.0);
            string nonNumericInput = "1.0";

            bool result = feet1.Equals(nonNumericInput);

            Assert.That(result, Is.False, "A Feet object should not be equal to a non-Feet object (type safety check).");
        }

        [Test]
        public void GivenSameFeetReference_WhenCompared_ThenShouldBeEqual()
        {
            Feet feet1 = new Feet(1.0);

            bool result = feet1.Equals(feet1);

            Assert.That(result, Is.True, "A Feet object should always be equal to itself (reflexive property).");
        }

        [Test]
        public void GivenTwoEqualFeet_WhenComparedSymmetrically_ThenBothShouldBeEqual()
        {
            // Arrange
            Feet feet1 = new Feet(3.0);
            Feet feet2 = new Feet(3.0);

            // Act
            bool result1 = feet1.Equals(feet2);
            bool result2 = feet2.Equals(feet1);

            // Assert
            Assert.That(result1, Is.True, "feet1.Equals(feet2) should be true (symmetric property).");
            Assert.That(result2, Is.True, "feet2.Equals(feet1) should be true (symmetric property).");
        }

        [Test]
        public void GivenThreeEqualFeet_WhenComparedTransitively_ThenAllShouldBeEqual()
        {
            Feet feetA = new Feet(5.0);
            Feet feetB = new Feet(5.0);
            Feet feetC = new Feet(5.0);

            Assert.That(feetA.Equals(feetB), Is.True, "feetA should equal feetB.");
            Assert.That(feetB.Equals(feetC), Is.True, "feetB should equal feetC.");
            Assert.That(feetA.Equals(feetC), Is.True, "feetA should equal feetC (transitive property).");
        }
    }
}