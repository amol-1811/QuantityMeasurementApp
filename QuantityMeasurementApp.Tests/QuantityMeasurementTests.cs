using QuantityMeasurementApp.Models;
using static QuantityMeasurementApp.QuantityMeasurementApp;

namespace QuantityMeasurementApp.Tests;

[TestFixture]
public class QuantityMeasurementTests
{
    private const double Epsilon = 1e-2;

    //feet equality tests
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
        Inches i1 = new(1.0);
        Inches i2 = new(1.0);
        Assert.That(i1.Equals(i2), Is.True);
    }

    [Test]
    public void GivenTwoInchesWithDifferentValues_WhenCompared_ThenShouldNotBeEqual()
    {
        Inches i1 = new(1.0);
        Inches i2 = new(2.0);
        Assert.That(i1.Equals(i2), Is.False);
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

    //cross-unit equality tests

    [Test]
    public void GivenOneFeetAnd12Inches_WhenCompared_ThenShouldBeEqual()
    {
        Length feet = new(1.0, LengthUnit.Feet);
        Length inches = new(12.0, LengthUnit.Inches);
        Assert.That(feet.Equals(inches), Is.True);
    }

    [Test]
    public void GivenOneYardAnd36Inches_WhenCompared_ThenShouldBeEqual()
    {
        Length yard = new(1.0, LengthUnit.Yards);
        Length inches = new(36.0, LengthUnit.Inches);
        Assert.That(yard.Equals(inches), Is.True);
    }

    [Test]
    public void GivenOneYardAndThreeFeet_WhenCompared_ThenShouldBeEqual()
    {
        Length yard = new(1.0, LengthUnit.Yards);
        Length feet = new(3.0, LengthUnit.Feet);
        Assert.That(yard.Equals(feet), Is.True);
    }

    [Test]
    public void GivenOneCmAnd0Point393701Inches_WhenCompared_ThenShouldBeEqual()
    {
        Length cm = new(1.0, LengthUnit.Centimeters);
        Length inches = new(0.393701, LengthUnit.Inches);
        Assert.That(cm.Equals(inches), Is.True);
    }

    [Test]
    public void Given30Point48CmAndOneFoot_WhenCompared_ThenShouldBeEqual()
    {
        Length cm = new(30.48, LengthUnit.Centimeters);
        Length feet = new(1.0, LengthUnit.Feet);
        Assert.That(cm.Equals(feet), Is.True);
    }

    // unit conversion tests

    [Test]
    public void GivenOneFoot_WhenConvertedToInches_ThenShouldReturn12()
    {
        double result = Length.Convert(1.0, LengthUnit.Feet, LengthUnit.Inches);
        Assert.That(result, Is.EqualTo(12.0).Within(Epsilon));
    }

    [Test]
    public void Given24Inches_WhenConvertedToFeet_ThenShouldReturn2()
    {
        double result = Length.Convert(24.0, LengthUnit.Inches, LengthUnit.Feet);
        Assert.That(result, Is.EqualTo(2.0).Within(Epsilon));
    }

    [Test]
    public void GivenOneYard_WhenConvertedToInches_ThenShouldReturn36()
    {
        double result = Length.Convert(1.0, LengthUnit.Yards, LengthUnit.Inches);
        Assert.That(result, Is.EqualTo(36.0).Within(Epsilon));
    }

    [Test]
    public void Given72Inches_WhenConvertedToYards_ThenShouldReturn2()
    {
        double result = Length.Convert(72.0, LengthUnit.Inches, LengthUnit.Yards);
        Assert.That(result, Is.EqualTo(2.0).Within(Epsilon));
    }

    [Test]
    public void Given6Feet_WhenConvertedToYards_ThenShouldReturn2()
    {
        double result = Length.Convert(6.0, LengthUnit.Feet, LengthUnit.Yards);
        Assert.That(result, Is.EqualTo(2.0).Within(Epsilon));
    }

    [Test]
    public void Given3Yards_WhenConvertedToFeet_ThenShouldReturn9()
    {
        double result = Length.Convert(3.0, LengthUnit.Yards, LengthUnit.Feet);
        Assert.That(result, Is.EqualTo(9.0).Within(Epsilon));
    }

    [Test]
    public void Given2Point54Cm_WhenConvertedToInches_ThenShouldReturnApprox1()
    {
        double result = Length.Convert(2.54, LengthUnit.Centimeters, LengthUnit.Inches);
        Assert.That(result, Is.EqualTo(1.0).Within(Epsilon));
    }

}