using NUnit.Framework;
using QuantityMeasurementApp.Models;
using static QuantityMeasurementApp.QuantityMeasurementApp;

namespace QuantityMeasurementApp.Tests;

[TestFixture]
public class QuantityMeasurementTests
{
    // feet equals tests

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

    // inch equals tests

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

    // yard equals tests

    [Test]
    public void GivenTwoYardsWithSameValue_WhenCompared_ThenShouldBeEqual()
    {
        Length yard1 = new(1.0, LengthUnit.Yards);
        Length yard2 = new(1.0, LengthUnit.Yards);
        Assert.That(yard1.Equals(yard2), Is.True);
    }

    [Test]
    public void GivenTwoYardsWithDifferentValues_WhenCompared_ThenShouldNotBeEqual()
    {
        Length yard1 = new(1.0, LengthUnit.Yards);
        Length yard2 = new(2.0, LengthUnit.Yards);
        Assert.That(yard1.Equals(yard2), Is.False);
    }

    [Test]
    public void GivenYardAndNull_WhenCompared_ThenShouldNotBeEqual()
    {
        Length yard = new(1.0, LengthUnit.Yards);
        Assert.That(yard.Equals(null), Is.False);
    }

    [Test]
    public void GivenSameYardReference_WhenCompared_ThenShouldBeEqual()
    {
        Length yard = new(1.0, LengthUnit.Yards);
        Assert.That(yard.Equals(yard), Is.True);
    }

    //yard cross-unit equals tests

    [Test]
    public void GivenOneYardAndThreeFeet_WhenCompared_ThenShouldBeEqual()
    {
        Length yard = new(1.0, LengthUnit.Yards);
        Length feet = new(3.0, LengthUnit.Feet);
        Assert.That(yard.Equals(feet), Is.True);
    }

    [Test]
    public void GivenThreeFeetAndOneYard_WhenCompared_ThenShouldBeEqual()
    {
        Length feet = new(3.0, LengthUnit.Feet);
        Length yard = new(1.0, LengthUnit.Yards);
        Assert.That(feet.Equals(yard), Is.True);
    }

    [Test]
    public void GivenOneYardAnd36Inches_WhenCompared_ThenShouldBeEqual()
    {
        Length yard = new(1.0, LengthUnit.Yards);
        Length inches = new(36.0, LengthUnit.Inches);
        Assert.That(yard.Equals(inches), Is.True);
    }

    [Test]
    public void Given36InchesAndOneYard_WhenCompared_ThenShouldBeEqual()
    {
        Length inches = new(36.0, LengthUnit.Inches);
        Length yard = new(1.0, LengthUnit.Yards);
        Assert.That(inches.Equals(yard), Is.True);
    }

    [Test]
    public void GivenOneYardAndTwoFeet_WhenCompared_ThenShouldNotBeEqual()
    {
        Length yard = new(1.0, LengthUnit.Yards);
        Length feet = new(2.0, LengthUnit.Feet);
        Assert.That(yard.Equals(feet), Is.False);
    }

    //centimeter equals tests

    [Test]
    public void GivenTwoCentimetersWithSameValue_WhenCompared_ThenShouldBeEqual()
    {
        Length cm1 = new(2.0, LengthUnit.Centimeters);
        Length cm2 = new(2.0, LengthUnit.Centimeters);
        Assert.That(cm1.Equals(cm2), Is.True);
    }

    [Test]
    public void GivenTwoCentimetersWithDifferentValues_WhenCompared_ThenShouldNotBeEqual()
    {
        Length cm1 = new(1.0, LengthUnit.Centimeters);
        Length cm2 = new(2.0, LengthUnit.Centimeters);
        Assert.That(cm1.Equals(cm2), Is.False);
    }

    [Test]
    public void GivenCentimeterAndNull_WhenCompared_ThenShouldNotBeEqual()
    {
        Length cm = new(1.0, LengthUnit.Centimeters);
        Assert.That(cm.Equals(null), Is.False);
    }

    [Test]
    public void GivenSameCentimeterReference_WhenCompared_ThenShouldBeEqual()
    {
        Length cm = new(1.0, LengthUnit.Centimeters);
        Assert.That(cm.Equals(cm), Is.True);
    }

    //centimeter cross-unit equals tests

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

    [Test]
    public void GivenOneCmAndOneFoot_WhenCompared_ThenShouldNotBeEqual()
    {
        Length cm = new(1.0, LengthUnit.Centimeters);
        Length feet = new(1.0, LengthUnit.Feet);
        Assert.That(cm.Equals(feet), Is.False);
    }

    //transitive equals tests

    [Test]
    public void GivenYardFeetInches_WhenComparedTransitively_ThenAllShouldBeEqual()
    {
        Length yard = new(1.0, LengthUnit.Yards);
        Length feet = new(3.0, LengthUnit.Feet);
        Length inches = new(36.0, LengthUnit.Inches);

        Assert.That(yard.Equals(feet), Is.True);
        Assert.That(feet.Equals(inches), Is.True);
        Assert.That(yard.Equals(inches), Is.True);
    }

    [Test]
    public void GivenComplexScenario_TwoYards_WhenCompared_ThenAllShouldBeEqual()
    {
        Length yard = new(2.0, LengthUnit.Yards);
        Length feet = new(6.0, LengthUnit.Feet);
        Length inches = new(72.0, LengthUnit.Inches);

        Assert.That(yard.Equals(feet), Is.True);
        Assert.That(feet.Equals(inches), Is.True);
        Assert.That(yard.Equals(inches), Is.True);
    }
}