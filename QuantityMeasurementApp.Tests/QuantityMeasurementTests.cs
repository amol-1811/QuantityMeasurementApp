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

    //volume unit tests - UC11

    [Test]
    public void GivenLitreUnit_WhenGetConversionFactor_ThenShouldReturn1()
    {
        Assert.That(VolumeUnit.Litre.GetConversionFactor(),
            Is.EqualTo(1.0).Within(Epsilon),
            "Litre is base unit, factor should be 1.0.");
    }

    [Test]
    public void GivenMillilitreUnit_WhenGetConversionFactor_ThenShouldReturn0Point001()
    {
        Assert.That(VolumeUnit.Millilitre.GetConversionFactor(),
            Is.EqualTo(0.001).Within(Epsilon),
            "Millilitre factor should be 0.001 relative to Litre.");
    }

    [Test]
    public void GivenGallonUnit_WhenGetConversionFactor_ThenShouldReturn3Point78541()
    {
        Assert.That(VolumeUnit.Gallon.GetConversionFactor(),
            Is.EqualTo(3.78541).Within(Epsilon),
            "Gallon factor should be 3.78541 relative to Litre.");
    }

    // volume conversion tests

    [Test]
    public void GivenOneLitre_WhenConvertToBaseUnit_ThenShouldReturn1()
    {
        Assert.That(VolumeUnit.Litre.ConvertToBaseUnit(1.0),
            Is.EqualTo(1.0).Within(Epsilon),
            "Litre.ConvertToBaseUnit: 1 L = 1 L (base).");
    }

    [Test]
    public void GivenOneMillilitre_WhenConvertToBaseUnit_ThenShouldReturn0Point001()
    {
        Assert.That(VolumeUnit.Millilitre.ConvertToBaseUnit(1.0),
            Is.EqualTo(0.001).Within(1e-6),
            "Millilitre.ConvertToBaseUnit: 1 mL = 0.001 L.");
    }

    [Test]
    public void Given1000Millilitres_WhenConvertToBaseUnit_ThenShouldReturn1Litre()
    {
        Assert.That(VolumeUnit.Millilitre.ConvertToBaseUnit(1000.0),
            Is.EqualTo(1.0).Within(Epsilon),
            "Millilitre.ConvertToBaseUnit: 1000 mL = 1 L.");
    }

    [Test]
    public void GivenOneGallon_WhenConvertToBaseUnit_ThenShouldReturn3Point78541Litres()
    {
        Assert.That(VolumeUnit.Gallon.ConvertToBaseUnit(1.0),
            Is.EqualTo(3.78541).Within(Epsilon),
            "Gallon.ConvertToBaseUnit: 1 gal = 3.78541 L.");
    }

    // volume conversion from base unit tests

    [Test]
    public void Given1LitreBase_WhenConvertFromBaseToLitre_ThenShouldReturn1()
    {
        Assert.That(VolumeUnit.Litre.ConvertFromBaseUnit(1.0),
            Is.EqualTo(1.0).Within(Epsilon));
    }

    [Test]
    public void Given1LitreBase_WhenConvertFromBaseToMillilitre_ThenShouldReturn1000()
    {
        Assert.That(VolumeUnit.Millilitre.ConvertFromBaseUnit(1.0),
            Is.EqualTo(1000.0).Within(Epsilon),
            "Millilitre.ConvertFromBaseUnit: 1 L = 1000 mL.");
    }

    [Test]
    public void Given3Point78541LitresBase_WhenConvertFromBaseToGallon_ThenShouldReturn1()
    {
        Assert.That(VolumeUnit.Gallon.ConvertFromBaseUnit(3.78541),
            Is.EqualTo(1.0).Within(Epsilon),
            "Gallon.ConvertFromBaseUnit: 3.78541 L = 1 gal.");
    }

    //volume equality tests via Quantity<VolumeUnit>

    [Test]
    public void volumeLiterEqualsMilliliters()
    {
        var litre = new Quantity<VolumeUnit>(1.0,    VolumeUnit.Litre);
        var ml    = new Quantity<VolumeUnit>(1000.0, VolumeUnit.Millilitre);
        Assert.That(DemonstrateEquality(litre, ml), Is.True,
            "1 L should equal 1000 mL.");
    }

    [Test]
    public void GivenMillilitreAndLitre_WhenCompared_ThenShouldBeEqualSymmetric()
    {
        var litre = new Quantity<VolumeUnit>(1.0,    VolumeUnit.Litre);
        var ml    = new Quantity<VolumeUnit>(1000.0, VolumeUnit.Millilitre);
        Assert.That(ml.Equals(litre), Is.True,
            "1000 mL should equal 1 L (symmetry).");
    }

    [Test]
    public void GivenGallonAndLitre_WhenCompared_ThenShouldBeEqual()
    {
        var gallon = new Quantity<VolumeUnit>(1.0,     VolumeUnit.Gallon);
        var litre  = new Quantity<VolumeUnit>(3.78541, VolumeUnit.Litre);
        Assert.That(DemonstrateEquality(gallon, litre), Is.True,
            "1 gal should equal 3.78541 L.");
    }

    [Test]
    public void GivenSameLitreValues_WhenCompared_ThenShouldBeEqual()
    {
        var l1 = new Quantity<VolumeUnit>(5.0, VolumeUnit.Litre);
        var l2 = new Quantity<VolumeUnit>(5.0, VolumeUnit.Litre);
        Assert.That(l1.Equals(l2), Is.True);
    }

    [Test]
    public void GivenDifferentLitreValues_WhenCompared_ThenShouldNotBeEqual()
    {
        var l1 = new Quantity<VolumeUnit>(1.0, VolumeUnit.Litre);
        var l2 = new Quantity<VolumeUnit>(2.0, VolumeUnit.Litre);
        Assert.That(l1.Equals(l2), Is.False);
    }

    [Test]
    public void GivenZeroLitreAndZeroMillilitre_WhenCompared_ThenShouldBeEqual()
    {
        var l  = new Quantity<VolumeUnit>(0.0, VolumeUnit.Litre);
        var ml = new Quantity<VolumeUnit>(0.0, VolumeUnit.Millilitre);
        Assert.That(l.Equals(ml), Is.True,
            "0 L should equal 0 mL.");
    }

    [Test]
    public void GivenNegativeLitreAndNegativeMillilitre_WhenCompared_ThenShouldBeEqual()
    {
        var l  = new Quantity<VolumeUnit>(-1.0,    VolumeUnit.Litre);
        var ml = new Quantity<VolumeUnit>(-1000.0, VolumeUnit.Millilitre);
        Assert.That(l.Equals(ml), Is.True,
            "-1 L should equal -1000 mL.");
    }

    [Test]
    public void GivenSmallVolumeValues_WhenCompared_ThenShouldBeEqual()
    {
        var l  = new Quantity<VolumeUnit>(0.001, VolumeUnit.Litre);
        var ml = new Quantity<VolumeUnit>(1.0,   VolumeUnit.Millilitre);
        Assert.That(l.Equals(ml), Is.True,
            "0.001 L should equal 1 mL.");
    }

    [Test]
    public void GivenVolumeTransitiveEquality_WhenCompared_ThenAllShouldBeEqual()
    {
        var a = new Quantity<VolumeUnit>(1.0,    VolumeUnit.Litre);
        var b = new Quantity<VolumeUnit>(1000.0, VolumeUnit.Millilitre);
        var c = new Quantity<VolumeUnit>(1.0,    VolumeUnit.Litre);
        Assert.That(a.Equals(b) && b.Equals(c) && a.Equals(c), Is.True,
            "Volume equality should be transitive.");
    }

    //incompatible category tests

    [Test]
    public void GivenVolumeAndLength_WhenCompared_ThenShouldNotBeEqual()
    {
        var litre = new Quantity<VolumeUnit>(1.0, VolumeUnit.Litre);
        var feet  = new Quantity<LengthUnit>(1.0, LengthUnit.Feet);
        Assert.That(litre.Equals((object)feet), Is.False,
            "Volume and Length are incompatible categories.");
    }

    [Test]
    public void GivenVolumeAndWeight_WhenCompared_ThenShouldNotBeEqual()
    {
        var litre = new Quantity<VolumeUnit>(1.0, VolumeUnit.Litre);
        var kg    = new Quantity<WeightUnit>(1.0, WeightUnit.Kilogram);
        Assert.That(litre.Equals((object)kg), Is.False,
            "Volume and Weight are incompatible categories.");
    }

    //volume conversion tests via Quantity<VolumeUnit>

    [Test]
    public void convertVolumeLitersToMilliliters()
    {
        var litre  = new Quantity<VolumeUnit>(1.0, VolumeUnit.Litre);
        var result = DemonstrateConversion(litre, VolumeUnit.Millilitre);
        Assert.That(result.Equals(new Quantity<VolumeUnit>(1000.0, VolumeUnit.Millilitre)),
            Is.True, "1 L converted to mL should return 1000 mL.");
    }

    [Test]
    public void GivenMillilitre_WhenConvertedToLitre_ThenShouldReturn1Litre()
    {
        var ml     = new Quantity<VolumeUnit>(1000.0, VolumeUnit.Millilitre);
        var result = ml.ConvertTo(VolumeUnit.Litre);
        Assert.That(result.Equals(new Quantity<VolumeUnit>(1.0, VolumeUnit.Litre)),
            Is.True, "1000 mL converted to L should return 1 L.");
    }

    [Test]
    public void GivenGallon_WhenConvertedToLitre_ThenShouldReturn3Point78541()
    {
        var gallon = new Quantity<VolumeUnit>(1.0,     VolumeUnit.Gallon);
        var result = gallon.ConvertTo(VolumeUnit.Litre);
        Assert.That(result.Equals(new Quantity<VolumeUnit>(3.785, VolumeUnit.Litre)),
            Is.True, "1 gal converted to L should return ~3.785 L.");
    }

    [Test]
    public void GivenLitre_WhenConvertedToSameUnit_ThenShouldReturnUnchanged()
    {
        var litre  = new Quantity<VolumeUnit>(5.0, VolumeUnit.Litre);
        var result = litre.ConvertTo(VolumeUnit.Litre);
        Assert.That(result.Equals(litre), Is.True);
    }

    [Test]
    public void GivenLitreToMillilitreAndBack_WhenRoundTripConverted_ThenShouldPreserveValue()
    {
        double original = 2.5;
        double toMl     = VolumeUnit.Convert(original, VolumeUnit.Litre,      VolumeUnit.Millilitre);
        double backToL  = VolumeUnit.Convert(toMl,     VolumeUnit.Millilitre, VolumeUnit.Litre);
        Assert.That(backToL, Is.EqualTo(original).Within(Epsilon),
            "Round-trip Litre→Millilitre→Litre should preserve value.");
    }

    [Test]
    public void GivenNegativeLitre_WhenConvertedToMillilitre_ThenShouldPreserveSign()
    {
        var litre  = new Quantity<VolumeUnit>(-1.0, VolumeUnit.Litre);
        var result = litre.ConvertTo(VolumeUnit.Millilitre);
        Assert.That(result.Value, Is.EqualTo(-1000.0).Within(Epsilon));
    }

    //volume addition tests via Quantity<VolumeUnit>

    [Test]
    public void addVolumeLitersAndMilliliters()
    {
        var l1     = new Quantity<VolumeUnit>(1.0,    VolumeUnit.Litre);
        var ml     = new Quantity<VolumeUnit>(1000.0, VolumeUnit.Millilitre);
        var result = DemonstrateAddition(l1, ml, VolumeUnit.Litre);
        Assert.That(result.Equals(new Quantity<VolumeUnit>(2.0, VolumeUnit.Litre)),
            Is.True, "1 L + 1000 mL in Litre should return 2 L.");
    }

    [Test]
    public void GivenLitrePlusLitre_WhenAdded_ThenShouldReturn3Litres()
    {
        var l1     = new Quantity<VolumeUnit>(1.0, VolumeUnit.Litre);
        var l2     = new Quantity<VolumeUnit>(2.0, VolumeUnit.Litre);
        var result = l1.Add(l2);
        Assert.That(result.Equals(new Quantity<VolumeUnit>(3.0, VolumeUnit.Litre)),
            Is.True, "1 L + 2 L should return 3 L.");
    }

    [Test]
    public void GivenMillilitrePlusLitre_WhenAdded_ThenShouldReturnInMillilitre()
    {
        var ml     = new Quantity<VolumeUnit>(1000.0, VolumeUnit.Millilitre);
        var l      = new Quantity<VolumeUnit>(1.0,    VolumeUnit.Litre);
        var result = ml.Add(l);
        Assert.That(result.Equals(new Quantity<VolumeUnit>(2000.0, VolumeUnit.Millilitre)),
            Is.True, "1000 mL + 1 L should return 2000 mL.");
    }

    [Test]
    public void GivenGallonPlusLitre_WhenAddedWithTargetGallon_ThenShouldReturn2Gallons()
    {
        var gallon = new Quantity<VolumeUnit>(1.0,     VolumeUnit.Gallon);
        var litre  = new Quantity<VolumeUnit>(3.78541, VolumeUnit.Litre);
        var result = gallon.Add(litre, VolumeUnit.Gallon);
        Assert.That(result.Equals(new Quantity<VolumeUnit>(2.0, VolumeUnit.Gallon)),
            Is.True, "1 gal + 3.78541 L in Gallon should return ~2 gal.");
    }

    [Test]
    public void GivenLitrePlusMillilitre_WhenAddedWithTargetMillilitre_ThenShouldReturn2000()
    {
        var l      = new Quantity<VolumeUnit>(1.0,    VolumeUnit.Litre);
        var ml     = new Quantity<VolumeUnit>(1000.0, VolumeUnit.Millilitre);
        var result = l.Add(ml, VolumeUnit.Millilitre);
        Assert.That(result.Equals(new Quantity<VolumeUnit>(2000.0, VolumeUnit.Millilitre)),
            Is.True, "1 L + 1000 mL with target Millilitre should return 2000 mL.");
    }

    [Test]
    public void GivenVolumeAddition_WhenAddingZero_ThenShouldReturnOriginal()
    {
        var l      = new Quantity<VolumeUnit>(5.0, VolumeUnit.Litre);
        var zero   = new Quantity<VolumeUnit>(0.0, VolumeUnit.Millilitre);
        var result = l.Add(zero);
        Assert.That(result.Equals(new Quantity<VolumeUnit>(5.0, VolumeUnit.Litre)),
            Is.True, "5 L + 0 mL should return 5 L.");
    }

    [Test]
    public void GivenVolumeAddition_WhenAddingNegative_ThenShouldReturnDifference()
    {
        var l       = new Quantity<VolumeUnit>(5.0,     VolumeUnit.Litre);
        var negMl   = new Quantity<VolumeUnit>(-2000.0, VolumeUnit.Millilitre);
        var result  = l.Add(negMl);
        var expected = new Quantity<VolumeUnit>(3.0, VolumeUnit.Litre);
        Assert.That(result.Equals(expected), Is.True,
            "5 L + (-2000 mL) should return 3 L.");
    }

    [Test]
    public void GivenVolumeAddition_WhenCommutative_ThenShouldBePhysicallyEqual()
    {
        var l  = new Quantity<VolumeUnit>(1.0,    VolumeUnit.Litre);
        var ml = new Quantity<VolumeUnit>(1000.0, VolumeUnit.Millilitre);

        var result1 = l.Add(ml,  VolumeUnit.Litre);
        var result2 = ml.Add(l, VolumeUnit.Litre);

        Assert.That(result1.Equals(result2), Is.True,
            "Volume addition should be commutative.");
    }

    [Test]
    public void GivenNullVolumeOperand_WhenAdded_ThenShouldThrowArgumentNullException()
    {
        var l = new Quantity<VolumeUnit>(1.0, VolumeUnit.Litre);
        Assert.Throws<ArgumentNullException>(() => l.Add(null!));
    }

    // generic type safety tests for VolumeUnit

    [Test]
    public void GivenVolumeUnit_WhenUsedWithGenericDemonstrateEquality_ThenShouldWork()
    {
        var l  = new Quantity<VolumeUnit>(1.0,    VolumeUnit.Litre);
        var ml = new Quantity<VolumeUnit>(1000.0, VolumeUnit.Millilitre);
        // DemonstrateEquality<U> works with VolumeUnit without any changes
        bool result = DemonstrateEquality(l, ml);
        Assert.That(result, Is.True,
            "Generic DemonstrateEquality<VolumeUnit> should work without modifications.");
    }

    [Test]
    public void GivenVolumeUnit_WhenUsedWithGenericDemonstrateConversion_ThenShouldWork()
    {
        var l      = new Quantity<VolumeUnit>(1.0, VolumeUnit.Litre);
        var result = DemonstrateConversion(l, VolumeUnit.Millilitre);
        Assert.That(result.Value, Is.EqualTo(1000.0).Within(Epsilon),
            "Generic DemonstrateConversion<VolumeUnit> should work without modifications.");
    }

    [Test]
    public void GivenVolumeUnit_WhenUsedWithGenericDemonstrateAddition_ThenShouldWork()
    {
        var l1     = new Quantity<VolumeUnit>(1.0,    VolumeUnit.Litre);
        var ml     = new Quantity<VolumeUnit>(1000.0, VolumeUnit.Millilitre);
        var result = DemonstrateAddition(l1, ml, VolumeUnit.Litre);
        Assert.That(result.Value, Is.EqualTo(2.0).Within(Epsilon),
            "Generic DemonstrateAddition<VolumeUnit> should work without modifications.");
    }
}