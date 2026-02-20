using NUnit.Framework;
using static QuantityMeasurementApp.QuantityMeasurementApp;

namespace QuantityMeasurementApp.Tests;

[TestFixture]
public class QuantityMeasurementTests
{
    // feet equality tests

    [Test]
    public void GivenTwoFeetWithSameValue_WhenCompared_ThenShouldBeEqual()
    {
        Feet feet1 = new(1.0);
        Feet feet2 = new(1.0);

        Assert.That(feet1.Equals(feet2), Is.True);
    }

    [Test]
    public void GivenTwoFeetWithDifferentValues_WhenCompared_ThenShouldNotBeEqual()
    {
        Feet feet1 = new(1.0);
        Feet feet2 = new(2.0);

        Assert.That(feet1.Equals(feet2), Is.False);
    }

    [Test]
    public void GivenFeetAndNull_WhenCompared_ThenShouldNotBeEqual()
    {
        Feet feet = new(1.0);

        Assert.That(feet.Equals(null), Is.False);
    }

    [Test]
    public void GivenFeetAndDifferentClass_WhenCompared_ThenShouldNotBeEqual()
    {
        Feet feet = new(1.0);
        string nonFeet = "1.0";

        Assert.That(feet.Equals(nonFeet), Is.False);
    }

    [Test]
    public void GivenSameFeetReference_WhenCompared_ThenShouldBeEqual()
    {
        Feet feet = new(1.0);

        Assert.That(feet.Equals(feet), Is.True);
    }

    [Test]
    public void GivenTwoEqualFeet_WhenComparedSymmetrically_ThenBothShouldBeEqual()
    {
        Feet f1 = new(3.0);
        Feet f2 = new(3.0);

        Assert.That(f1.Equals(f2), Is.True);
        Assert.That(f2.Equals(f1), Is.True);
    }

    [Test]
    public void GivenThreeEqualFeet_WhenComparedTransitively_ThenAllShouldBeEqual()
    {
        Feet a = new(5.0);
        Feet b = new(5.0);
        Feet c = new(5.0);

        Assert.That(a.Equals(b), Is.True);
        Assert.That(b.Equals(c), Is.True);
        Assert.That(a.Equals(c), Is.True);
    }

    // inches equality tests

    [Test]
    public void GivenTwoInchesWithSameValue_WhenCompared_ThenShouldBeEqual()
    {
        Inches inches1 = new(1.0);
        Inches inches2 = new(1.0);

        Assert.That(inches1.Equals(inches2), Is.True);
    }

    [Test]
    public void GivenTwoInchesWithDifferentValues_WhenCompared_ThenShouldNotBeEqual()
    {
        Inches inches1 = new(1.0);
        Inches inches2 = new(2.0);

        Assert.That(inches1.Equals(inches2), Is.False);
    }

    [Test]
    public void GivenInchesAndNull_WhenCompared_ThenShouldNotBeEqual()
    {
        Inches inches = new(1.0);

        Assert.That(inches.Equals(null), Is.False);
    }

    [Test]
    public void GivenInchesAndDifferentClass_WhenCompared_ThenShouldNotBeEqual()
    {
        Inches inches = new(1.0);
        string nonInches = "1.0";

        Assert.That(inches.Equals(nonInches), Is.False);
    }

    [Test]
    public void GivenSameInchesReference_WhenCompared_ThenShouldBeEqual()
    {
        Inches inches = new(1.0);

        Assert.That(inches.Equals(inches), Is.True);
    }

    // cross-class equality tests

    [Test]
    public void GivenFeetAndInchesWithSameNumericValue_WhenCompared_ThenShouldNotBeEqual()
    {
        Feet feet = new(1.0);
        Inches inches = new(1.0);

        Assert.That(feet.Equals(inches), Is.False);
    }

    [Test]
    public void GivenThreeEqualInches_WhenComparedTransitively_ThenAllShouldBeEqual()
    {
        Inches a = new(5.0);
        Inches b = new(5.0);
        Inches c = new(5.0);

        Assert.That(a.Equals(b), Is.True);
        Assert.That(b.Equals(c), Is.True);
        Assert.That(a.Equals(c), Is.True);
    }
}