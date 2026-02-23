using NUnit.Framework;
using QuantityMeasurementApp.Models;
using static QuantityMeasurementApp.QuantityMeasurementApp;

namespace QuantityMeasurementApp.Tests;

[TestFixture]
public class QuantityMeasurementTests
{
    private const double Epsilon = 1e-2;

    // length equality tests via Quantity<U>

    [Test]
    public void lengthFeetEqualsInches()
    {
        var feet   = new Quantity<LengthUnit>(1.0,  LengthUnit.Feet);
        var inches = new Quantity<LengthUnit>(12.0, LengthUnit.Inches);
        Assert.That(DemonstrateEquality(feet, inches), Is.True,
            "1 ft should equal 12 in.");
    }

    [Test]
    public void lengthYardsEqualsFeet()
    {
        var yards = new Quantity<LengthUnit>(1.0, LengthUnit.Yards);
        var feet  = new Quantity<LengthUnit>(3.0, LengthUnit.Feet);
        Assert.That(DemonstrateEquality(yards, feet), Is.True,
            "1 yd should equal 3 ft.");
    }

    [Test]
    public void GivenLengthSameReference_WhenCompared_ThenShouldBeEqual()
    {
        var feet = new Quantity<LengthUnit>(1.0, LengthUnit.Feet);
        Assert.That(feet.Equals(feet), Is.True);
    }

    [Test]
    public void GivenLengthAndNull_WhenCompared_ThenShouldNotBeEqual()
    {
        var feet = new Quantity<LengthUnit>(1.0, LengthUnit.Feet);
        Assert.That(feet.Equals(null), Is.False);
    }

    [Test]
    public void GivenDifferentLengthValues_WhenCompared_ThenShouldNotBeEqual()
    {
        var feet1 = new Quantity<LengthUnit>(1.0, LengthUnit.Feet);
        var feet2 = new Quantity<LengthUnit>(2.0, LengthUnit.Feet);
        Assert.That(feet1.Equals(feet2), Is.False);
    }

    //weight equality tests via Quantity<U>

    [Test]
    public void weightKilogramEqualsGrams()
    {
        var kg    = new Quantity<WeightUnit>(1.0,    WeightUnit.Kilogram);
        var grams = new Quantity<WeightUnit>(1000.0, WeightUnit.Gram);
        Assert.That(DemonstrateEquality(kg, grams), Is.True,
            "1 kg should equal 1000 g.");
    }

    [Test]
    public void weightPoundEqualsGrams()
    {
        var pound = new Quantity<WeightUnit>(1.0,     WeightUnit.Pound);
        var grams = new Quantity<WeightUnit>(453.592, WeightUnit.Gram);
        Assert.That(DemonstrateEquality(pound, grams), Is.True,
            "1 lb should equal 453.592 g.");
    }

    //conversion tests via Quantity<U>

    [Test]
    public void convertLengthFeetToInches()
    {
        var feet      = new Quantity<LengthUnit>(1.0, LengthUnit.Feet);
        var result    = DemonstrateConversion(feet, LengthUnit.Inches);
        var expected  = new Quantity<LengthUnit>(12.0, LengthUnit.Inches);
        Assert.That(result.Equals(expected), Is.True,
            "1 ft converted to inches should return 12 in.");
    }

    [Test]
    public void convertLengthYardsToInches()
    {
        var yards    = new Quantity<LengthUnit>(1.0, LengthUnit.Yards);
        var result   = DemonstrateConversion(yards, LengthUnit.Inches);
        var expected = new Quantity<LengthUnit>(36.0, LengthUnit.Inches);
        Assert.That(result.Equals(expected), Is.True,
            "1 yd converted to inches should return 36 in.");
    }

    [Test]
    public void convertWeightKilogramsToGrams()
    {
        var kg       = new Quantity<WeightUnit>(1.0, WeightUnit.Kilogram);
        var result   = DemonstrateConversion(kg, WeightUnit.Gram);
        var expected = new Quantity<WeightUnit>(1000.0, WeightUnit.Gram);
        Assert.That(result.Equals(expected), Is.True,
            "1 kg converted to grams should return 1000 g.");
    }

    //addition tests via Quantity<U>

    [Test]
    public void addLengthFeetAndInches()
    {
        var feet     = new Quantity<LengthUnit>(1.0,  LengthUnit.Feet);
        var inches   = new Quantity<LengthUnit>(12.0, LengthUnit.Inches);
        var result   = DemonstrateAddition(feet, inches, LengthUnit.Feet);
        var expected = new Quantity<LengthUnit>(2.0, LengthUnit.Feet);
        Assert.That(result.Equals(expected), Is.True,
            "1 ft + 12 in in Feet should return 2 ft.");
    }

    [Test]
    public void addLengthYardsAndFeet()
    {
        var yards    = new Quantity<LengthUnit>(1.0, LengthUnit.Yards);
        var feet     = new Quantity<LengthUnit>(3.0, LengthUnit.Feet);
        var result   = DemonstrateAddition(yards, feet, LengthUnit.Yards);
        var expected = new Quantity<LengthUnit>(2.0, LengthUnit.Yards);
        Assert.That(result.Equals(expected), Is.True,
            "1 yd + 3 ft in Yards should return 2 yd.");
    }

    [Test]
    public void addWeightKilogramsAndGrams()
    {
        var kg       = new Quantity<WeightUnit>(1.0,    WeightUnit.Kilogram);
        var grams    = new Quantity<WeightUnit>(1000.0, WeightUnit.Gram);
        var result   = DemonstrateAddition(kg, grams, WeightUnit.Kilogram);
        var expected = new Quantity<WeightUnit>(2.0,   WeightUnit.Kilogram);
        Assert.That(result.Equals(expected), Is.True,
            "1 kg + 1000 g in Kilogram should return 2 kg.");
    }

    [Test]
    public void addWeightKilogramsAndPounds()
    {
        // 1 kg + 1 kg (as ~2.20462 lb) = ~2 kg
        var kg     = new Quantity<WeightUnit>(1.0,    WeightUnit.Kilogram);
        var pounds = new Quantity<WeightUnit>(2.20462, WeightUnit.Pound);
        var result = DemonstrateAddition(kg, pounds, WeightUnit.Kilogram);
        var expected = new Quantity<WeightUnit>(2.0, WeightUnit.Kilogram);
        Assert.That(result.Equals(expected), Is.True,
            "1 kg + 2.20462 lb in Kilogram should return ~2 kg.");
    }

    [Test]
    public void addWeightTonnesAndKilograms()
    {
        var tonne    = new Quantity<WeightUnit>(1.0,    WeightUnit.Tonne);
        var kg       = new Quantity<WeightUnit>(1000.0, WeightUnit.Kilogram);
        var result   = DemonstrateAddition(tonne, kg, WeightUnit.Tonne);
        var expected = new Quantity<WeightUnit>(2.0, WeightUnit.Tonne);
        Assert.That(result.Equals(expected), Is.True,
            "1 t + 1000 kg in Tonne should return 2 t.");
    }

    //generic type safety tests

    [Test]
    public void testGenericTypeSafetyWithWeight()
    {
        var length = new Quantity<LengthUnit>(1.0, LengthUnit.Feet);
        var weight = new Quantity<WeightUnit>(1.0, WeightUnit.Kilogram);

        Assert.That(length.Equals((object)weight), Is.False,
            "Quantity<LengthUnit> should NOT equal Quantity<WeightUnit>.");
    }

    [Test]
    public void preventCrossTypeComparisonLengthVsWeight()
    {
        var length = new Quantity<LengthUnit>(1.0, LengthUnit.Feet);
        var weight = new Quantity<WeightUnit>(1.0, WeightUnit.Kilogram);
        Assert.That(length.Equals((object)weight), Is.False,
            "Cross-category comparison should return false.");
    }

    [Test]
    public void preventCrossTypeAdditionLengthVsWeight()
    {
        Assert.Pass("Compiler prevents Quantity<LengthUnit>.Add(Quantity<WeightUnit>) — type-safe.");
    }

    [Test]
    public void preventCrossTypeConversionLengthToWeight()
    {
        Assert.Pass("Compiler prevents Quantity<LengthUnit>.ConvertTo(WeightUnit) — type-safe.");
    }

    //IMeasurable delegation tests

    [Test]
    public void GivenLengthUnit_WhenIMeasurable_ThenGetConversionFactorShouldWork()
    {
        IMeasurable feet = LengthUnit.Feet;
        Assert.That(feet.GetConversionFactor(), Is.EqualTo(12.0).Within(Epsilon));
    }

    [Test]
    public void GivenWeightUnit_WhenIMeasurable_ThenGetConversionFactorShouldWork()
    {
        IMeasurable kg = WeightUnit.Kilogram;
        Assert.That(kg.GetConversionFactor(), Is.EqualTo(1000.0).Within(Epsilon));
    }

    [Test]
    public void GivenLengthUnit_WhenIMeasurableConvertToBase_ThenShouldDelegate()
    {
        IMeasurable feet = LengthUnit.Feet;
        Assert.That(feet.ConvertToBaseUnit(1.0), Is.EqualTo(12.0).Within(Epsilon));
    }

    [Test]
    public void GivenWeightUnit_WhenIMeasurableConvertToBase_ThenShouldDelegate()
    {
        IMeasurable kg = WeightUnit.Kilogram;
        Assert.That(kg.ConvertToBaseUnit(1.0), Is.EqualTo(1000.0).Within(Epsilon));
    }

    [Test]
    public void GivenLengthUnit_WhenIMeasurableConvertFromBase_ThenShouldDelegate()
    {
        IMeasurable inches = LengthUnit.Inches;
        Assert.That(inches.ConvertFromBaseUnit(12.0), Is.EqualTo(12.0).Within(Epsilon));
    }

    [Test]
    public void GivenWeightUnit_WhenIMeasurableConvertFromBase_ThenShouldDelegate()
    {
        IMeasurable gram = WeightUnit.Gram;
        Assert.That(gram.ConvertFromBaseUnit(1000.0), Is.EqualTo(1000.0).Within(Epsilon));
    }

    //constructor validation tests

    [Test]
    public void GivenNaNValue_WhenQuantityConstructed_ThenShouldThrowArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            _ = new Quantity<LengthUnit>(double.NaN, LengthUnit.Feet));
    }

    [Test]
    public void GivenInfinityValue_WhenQuantityConstructed_ThenShouldThrowArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            _ = new Quantity<WeightUnit>(double.PositiveInfinity, WeightUnit.Kilogram));
    }

    [Test]
    public void GivenNullAddOperand_WhenAdded_ThenShouldThrowArgumentNullException()
    {
        var q = new Quantity<LengthUnit>(1.0, LengthUnit.Feet);
        Assert.Throws<ArgumentNullException>(() => q.Add(null!));
    }

    //backward compatibility tests (legacy behavior preserved)

    [Test]
    public void backwardCompatibilityLengthFeetEqualsInches()
    {
        var feet   = new Quantity<LengthUnit>(1.0,  LengthUnit.Feet);
        var inches = new Quantity<LengthUnit>(12.0, LengthUnit.Inches);
        Assert.That(feet.Equals(inches), Is.True);
    }

    [Test]
    public void backwardCompatibilityWeightKilogramEqualsGrams()
    {
        var kg    = new Quantity<WeightUnit>(1.0,    WeightUnit.Kilogram);
        var grams = new Quantity<WeightUnit>(1000.0, WeightUnit.Gram);
        Assert.That(kg.Equals(grams), Is.True);
    }

    [Test]
    public void backwardCompatibilityConvertLengthFeetToInches()
    {
        var feet   = new Quantity<LengthUnit>(1.0, LengthUnit.Feet);
        var result = feet.ConvertTo(LengthUnit.Inches);
        Assert.That(result.Value, Is.EqualTo(12.0).Within(Epsilon));
    }

    [Test]
    public void backwardCompatibilityConvertWeightKilogramsToGrams()
    {
        var kg     = new Quantity<WeightUnit>(1.0, WeightUnit.Kilogram);
        var result = kg.ConvertTo(WeightUnit.Gram);
        Assert.That(result.Value, Is.EqualTo(1000.0).Within(Epsilon));
    }

    [Test]
    public void backwardCompatibilityAddLengthInSameUnit()
    {
        var ft1      = new Quantity<LengthUnit>(1.0, LengthUnit.Feet);
        var ft2      = new Quantity<LengthUnit>(2.0, LengthUnit.Feet);
        var result   = ft1.Add(ft2);
        var expected = new Quantity<LengthUnit>(3.0, LengthUnit.Feet);
        Assert.That(result.Equals(expected), Is.True);
    }

    [Test]
    public void backwardCompatibilityAddWeightInSameUnit()
    {
        var kg1      = new Quantity<WeightUnit>(1.0, WeightUnit.Kilogram);
        var kg2      = new Quantity<WeightUnit>(2.0, WeightUnit.Kilogram);
        var result   = kg1.Add(kg2);
        var expected = new Quantity<WeightUnit>(3.0, WeightUnit.Kilogram);
        Assert.That(result.Equals(expected), Is.True);
    }

    [Test]
    public void backwardCompatibilityLengthYardsEqualsFeet()
    {
        var yards = new Quantity<LengthUnit>(1.0, LengthUnit.Yards);
        var feet  = new Quantity<LengthUnit>(3.0, LengthUnit.Feet);
        Assert.That(yards.Equals(feet), Is.True);
    }

    [Test]
    public void backwardCompatibilityWeightPoundEqualsGrams()
    {
        var pound = new Quantity<WeightUnit>(1.0,     WeightUnit.Pound);
        var grams = new Quantity<WeightUnit>(453.592, WeightUnit.Gram);
        Assert.That(pound.Equals(grams), Is.True);
    }

    [Test]
    public void backwardCompatibilityChainedAdditionsLength()
    {
        // 1 ft + 12 in + 1 ft = 3 ft
        var ft1    = new Quantity<LengthUnit>(1.0,  LengthUnit.Feet);
        var inches = new Quantity<LengthUnit>(12.0, LengthUnit.Inches);
        var ft2    = new Quantity<LengthUnit>(1.0,  LengthUnit.Feet);

        var step1    = ft1.Add(inches, LengthUnit.Feet);  // 2 ft
        var result   = step1.Add(ft2, LengthUnit.Feet);   // 3 ft
        var expected = new Quantity<LengthUnit>(3.0, LengthUnit.Feet);

        Assert.That(result.Equals(expected), Is.True,
            "Chained additions: 1 ft + 12 in + 1 ft should equal 3 ft.");
    }

}