using NUnit.Framework;
using QuantityMeasurementApp.Models;
using static QuantityMeasurementApp.QuantityMeasurementApp;

namespace QuantityMeasurementApp.Tests;

[TestFixture]
public class QuantityMeasurementTests
{
    private const double Epsilon = 1e-2;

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

    // cross-unit equality tests

    [Test]
    public void GivenOneFeetAnd12Inches_WhenCompared_ThenShouldBeEqual()
    {
        Length feet   = new(1.0,  LengthUnit.Feet);
        Length inches = new(12.0, LengthUnit.Inches);
        Assert.That(feet.Equals(inches), Is.True);
    }

    [Test]
    public void GivenOneYardAnd36Inches_WhenCompared_ThenShouldBeEqual()
    {
        Length yard   = new(1.0,  LengthUnit.Yards);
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
        Length cm     = new(1.0,      LengthUnit.Centimeters);
        Length inches = new(0.393701, LengthUnit.Inches);
        Assert.That(cm.Equals(inches), Is.True);
    }

    [Test]
    public void Given30Point48CmAndOneFoot_WhenCompared_ThenShouldBeEqual()
    {
        Length cm   = new(30.48, LengthUnit.Centimeters);
        Length feet = new(1.0,   LengthUnit.Feet);
        Assert.That(cm.Equals(feet), Is.True);
    }

    //unit conversion tests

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

    //addition tests

    [Test]
    public void GivenOneFeetAnd12Inches_WhenAdded_ThenShouldReturnTwoFeet()
    {
        Length length1  = new(1.0,  LengthUnit.Feet);
        Length length2  = new(12.0, LengthUnit.Inches);
        Length result   = LengthAddition(length1, length2);
        Length expected = new(2.0,  LengthUnit.Feet);

        Assert.That(LengthEquality(result, expected), Is.True);
    }

    //explicit target unit addition tests

    [Test]
    public void GivenFeetAndInches_WhenAddedWithTargetUnitInches_ThenShouldReturn24Inches()
    {
        // Explicit target = Inches (same as second operand)
        Length length1  = new(1.0,  LengthUnit.Feet);
        Length length2  = new(12.0, LengthUnit.Inches);
        Length result   = LengthAddition(length1, length2, LengthUnit.Inches);
        Length expected = new(24.0, LengthUnit.Inches);

        Assert.That(LengthEquality(result, expected), Is.True,
            "1 ft + 12 in with target Inches should return 24 in.");
    }

    [Test]
    public void GivenFeetAndInches_WhenAddedWithTargetUnitFeet_ThenShouldReturn2Feet()
    {
        // Explicit target = Feet (same as first operand)
        Length length1  = new(1.0,  LengthUnit.Feet);
        Length length2  = new(12.0, LengthUnit.Inches);
        Length result   = LengthAddition(length1, length2, LengthUnit.Feet);
        Length expected = new(2.0,  LengthUnit.Feet);

        Assert.That(LengthEquality(result, expected), Is.True,
            "1 ft + 12 in with target Feet should return 2 ft.");
    }

    [Test]
    public void GivenFeetAndInches_WhenAddedWithTargetUnitYards_ThenShouldReturnApprox0Point667Yards()
    {
        // Explicit target = Yards (different from both operands)
        Length length1  = new(1.0,  LengthUnit.Feet);
        Length length2  = new(12.0, LengthUnit.Inches);
        Length result   = LengthAddition(length1, length2, LengthUnit.Yards);
        Length expected = new(0.667, LengthUnit.Yards);

        Assert.That(LengthEquality(result, expected), Is.True,
            "1 ft + 12 in with target Yards should return ~0.667 yd.");
    }

    [Test]
    public void GivenTwoYardsAndThreeFeet_WhenAddedWithTargetUnitYards_ThenShouldReturn3Yards()
    {
        // target same as first operand
        Length length1  = new(2.0, LengthUnit.Yards);
        Length length2  = new(3.0, LengthUnit.Feet);
        Length result   = LengthAddition(length1, length2, LengthUnit.Yards);
        Length expected = new(3.0, LengthUnit.Yards);

        Assert.That(LengthEquality(result, expected), Is.True,
            "2 yd + 3 ft with target Yards should return 3 yd.");
    }

    [Test]
    public void GivenTwoYardsAndThreeFeet_WhenAddedWithTargetUnitFeet_ThenShouldReturn9Feet()
    {
        // target same as second operand
        Length length1  = new(2.0, LengthUnit.Yards);
        Length length2  = new(3.0, LengthUnit.Feet);
        Length result   = LengthAddition(length1, length2, LengthUnit.Feet);
        Length expected = new(9.0, LengthUnit.Feet);

        Assert.That(LengthEquality(result, expected), Is.True,
            "2 yd + 3 ft with target Feet should return 9 ft.");
    }

    [Test]
    public void Given36InchesAndOneYard_WhenAddedWithTargetUnitFeet_ThenShouldReturn6Feet()
    {
        Length length1  = new(36.0, LengthUnit.Inches);
        Length length2  = new(1.0,  LengthUnit.Yards);
        Length result   = LengthAddition(length1, length2, LengthUnit.Feet);
        Length expected = new(6.0,  LengthUnit.Feet);

        Assert.That(LengthEquality(result, expected), Is.True,
            "36 in + 1 yd with target Feet should return 6 ft.");
    }

    [Test]
    public void GivenTwoInches_WhenAddedWithTargetUnitCentimeters_ThenShouldReturnApprox5Point08Cm()
    {
        // Explicit target = Centimeters
        Length length1  = new(1.0, LengthUnit.Inches);
        Length length2  = new(1.0, LengthUnit.Inches);
        Length result   = LengthAddition(length1, length2, LengthUnit.Centimeters);
        Length expected = new(5.08, LengthUnit.Centimeters);

        Assert.That(LengthEquality(result, expected), Is.True,
            "1 in + 1 in with target Centimeters should return ~5.08 cm.");
    }

    [Test]
    public void GivenFeetAndInches_WhenAddedBothWaysWithSameTargetUnit_ThenShouldBeCommutative()
    {
        // Commutativity: add(A, B, target) == add(B, A, target)
        Length feet   = new(1.0,  LengthUnit.Feet);
        Length inches = new(12.0, LengthUnit.Inches);

        Length result1 = LengthAddition(feet,   inches, LengthUnit.Yards);
        Length result2 = LengthAddition(inches, feet,   LengthUnit.Yards);

        Assert.That(LengthEquality(result1, result2), Is.True,
            "Addition with explicit target unit should be commutative.");
    }

    [Test]
    public void GivenFiveFeetAndZeroInches_WhenAddedWithTargetUnitYards_ThenShouldReturnApprox1Point67Yards()
    {
        // Zero operand with explicit target
        Length length1  = new(5.0, LengthUnit.Feet);
        Length length2  = new(0.0, LengthUnit.Inches);
        Length result   = LengthAddition(length1, length2, LengthUnit.Yards);
        Length expected = new(1.667, LengthUnit.Yards);

        Assert.That(LengthEquality(result, expected), Is.True,
            "5 ft + 0 in with target Yards should return ~1.667 yd.");
    }

    [Test]
    public void GivenFiveFeetAndNegativeTwoFeet_WhenAddedWithTargetUnitInches_ThenShouldReturn36Inches()
    {
        // Negative value with explicit target
        Length length1  = new(5.0,  LengthUnit.Feet);
        Length length2  = new(-2.0, LengthUnit.Feet);
        Length result   = LengthAddition(length1, length2, LengthUnit.Inches);
        Length expected = new(36.0, LengthUnit.Inches);

        Assert.That(LengthEquality(result, expected), Is.True,
            "5 ft + (-2 ft) with target Inches should return 36 in.");
    }

    [Test]
    public void GivenNullSecondOperandWithTargetUnit_WhenAdded_ThenShouldThrowArgumentNullException()
    {
        Length length1 = new(1.0, LengthUnit.Feet);

        Assert.Throws<ArgumentNullException>(() =>
            length1.Add(null!, LengthUnit.Inches),
            "Add with null second operand should throw ArgumentNullException.");
    }

    [Test]
    public void GivenLargeFeetToInches_WhenAddedWithTargetUnitInches_ThenShouldReturn18000Inches()
    {
        // Large values: large to small scale
        Length length1  = new(1000.0, LengthUnit.Feet);
        Length length2  = new(500.0,  LengthUnit.Feet);
        Length result   = LengthAddition(length1, length2, LengthUnit.Inches);
        Length expected = new(18000.0, LengthUnit.Inches);

        Assert.That(LengthEquality(result, expected), Is.True,
            "1000 ft + 500 ft with target Inches should return 18000 in.");
    }

    [Test]
    public void Given12InchesAnd12Inches_WhenAddedWithTargetUnitYards_ThenShouldReturnApprox0Point667Yards()
    {
        // Small to large scale
        Length length1  = new(12.0, LengthUnit.Inches);
        Length length2  = new(12.0, LengthUnit.Inches);
        Length result   = LengthAddition(length1, length2, LengthUnit.Yards);
        Length expected = new(0.667, LengthUnit.Yards);

        Assert.That(LengthEquality(result, expected), Is.True,
            "12 in + 12 in with target Yards should return ~0.667 yd.");
    }

    [Test]
    public void GivenSameAddition_WhenResultExpressedInDifferentUnits_ThenShouldBePhysicallyEqual()
    {
        // Mathematical consistency: same addition, different target units
        // 1ft + 12in = 2ft = 24in — both should be physically equal
        Length feet   = new(1.0,  LengthUnit.Feet);
        Length inches = new(12.0, LengthUnit.Inches);

        Length resultInFeet   = LengthAddition(feet, inches, LengthUnit.Feet);
        Length resultInInches = LengthAddition(feet, inches, LengthUnit.Inches);

        Assert.That(LengthEquality(resultInFeet, resultInInches), Is.True,
            "2 ft and 24 in represent the same physical length.");
    }

    // standalone LengthUnit tests

    [Test]
    public void GivenFeetUnit_WhenGetConversionFactor_ThenShouldReturn12()
    {
        double factor = LengthUnit.Feet.GetConversionFactor();
        Assert.That(factor, Is.EqualTo(12.0).Within(Epsilon),
            "FEET conversion factor relative to Inches should be 12.0.");
    }

    [Test]
    public void GivenInchesUnit_WhenGetConversionFactor_ThenShouldReturn1()
    {
        double factor = LengthUnit.Inches.GetConversionFactor();
        Assert.That(factor, Is.EqualTo(1.0).Within(Epsilon),
            "INCHES conversion factor is 1.0 (base unit).");
    }

    [Test]
    public void GivenYardsUnit_WhenGetConversionFactor_ThenShouldReturn36()
    {
        double factor = LengthUnit.Yards.GetConversionFactor();
        Assert.That(factor, Is.EqualTo(36.0).Within(Epsilon),
            "YARDS conversion factor relative to Inches should be 36.0.");
    }

    [Test]
    public void GivenCentimetersUnit_WhenGetConversionFactor_ThenShouldReturnApprox0Point393701()
    {
        double factor = LengthUnit.Centimeters.GetConversionFactor();
        Assert.That(factor, Is.EqualTo(0.393701).Within(Epsilon),
            "CENTIMETERS conversion factor relative to Inches should be ~0.393701.");
    }

    //length unit conversion tests

    [Test]
    public void GivenFiveFeet_WhenConvertToBaseUnit_ThenShouldReturn60Inches()
    {
        double result = LengthUnit.Feet.ConvertToBaseUnit(5.0);
        Assert.That(result, Is.EqualTo(60.0).Within(Epsilon),
            "FEET.ConvertToBaseUnit: 5 ft should equal 60 in.");
    }

    [Test]
    public void Given12Inches_WhenConvertToBaseUnit_ThenShouldReturn12()
    {
        double result = LengthUnit.Inches.ConvertToBaseUnit(12.0);
        Assert.That(result, Is.EqualTo(12.0).Within(Epsilon),
            "INCHES.ConvertToBaseUnit: already in base unit, should return unchanged.");
    }

    [Test]
    public void GivenOneYard_WhenConvertToBaseUnit_ThenShouldReturn36Inches()
    {
        double result = LengthUnit.Yards.ConvertToBaseUnit(1.0);
        Assert.That(result, Is.EqualTo(36.0).Within(Epsilon),
            "YARDS.ConvertToBaseUnit: 1 yd should equal 36 in.");
    }

    [Test]
    public void Given1Cm_WhenConvertToBaseUnit_ThenShouldReturnApprox0Point393701Inches()
    {
        double result = LengthUnit.Centimeters.ConvertToBaseUnit(1.0);
        Assert.That(result, Is.EqualTo(0.393701).Within(Epsilon),
            "CENTIMETERS.ConvertToBaseUnit: 1 cm should equal ~0.393701 in.");
    }

    // conversion from base unit tests

    [Test]
    public void Given24InchesBase_WhenConvertFromBaseToFeet_ThenShouldReturn2()
    {
        double result = LengthUnit.Feet.ConvertFromBaseUnit(24.0);
        Assert.That(result, Is.EqualTo(2.0).Within(Epsilon),
            "FEET.ConvertFromBaseUnit: 24 in base should return 2 ft.");
    }

    [Test]
    public void Given12InchesBase_WhenConvertFromBaseToInches_ThenShouldReturn12()
    {
        double result = LengthUnit.Inches.ConvertFromBaseUnit(12.0);
        Assert.That(result, Is.EqualTo(12.0).Within(Epsilon),
            "INCHES.ConvertFromBaseUnit: base unit, should return unchanged.");
    }

    [Test]
    public void Given36InchesBase_WhenConvertFromBaseToYards_ThenShouldReturn1()
    {
        double result = LengthUnit.Yards.ConvertFromBaseUnit(36.0);
        Assert.That(result, Is.EqualTo(1.0).Within(Epsilon),
            "YARDS.ConvertFromBaseUnit: 36 in base should return 1 yd.");
    }

    [Test]
    public void Given1InchBase_WhenConvertFromBaseToCentimeters_ThenShouldReturnApprox2Point54()
    {
        double result = LengthUnit.Centimeters.ConvertFromBaseUnit(1.0);
        Assert.That(result, Is.EqualTo(2.54).Within(Epsilon),
            "CENTIMETERS.ConvertFromBaseUnit: 1 in base should return ~2.54 cm.");
    }

    //refactored Length tests to verify delegation to LengthUnit

    [Test]
    public void GivenRefactoredLength_WhenEqualityChecked_ThenShouldDelegateToUnit()
    {
        Length feet   = new(1.0,  LengthUnit.Feet);
        Length inches = new(12.0, LengthUnit.Inches);
        Assert.That(feet.Equals(inches), Is.True,
            "Refactored Equals() should delegate to LengthUnit.ConvertToBaseUnit().");
    }

    [Test]
    public void GivenRefactoredLength_WhenConvertTo_ThenShouldDelegateToUnit()
    {
        Length feet     = new(1.0, LengthUnit.Feet);
        Length result   = feet.ConvertTo(LengthUnit.Inches);
        Length expected = new(12.0, LengthUnit.Inches);
        Assert.That(result.Equals(expected), Is.True,
            "Refactored ConvertTo() should delegate to LengthUnit extension methods.");
    }

    [Test]
    public void GivenRefactoredLength_WhenAdd_ThenShouldDelegateToUnit()
    {
        Length feet     = new(1.0,  LengthUnit.Feet);
        Length inches   = new(12.0, LengthUnit.Inches);
        Length result   = feet.Add(inches);
        Length expected = new(2.0,  LengthUnit.Feet);
        Assert.That(result.Equals(expected), Is.True,
            "Refactored Add() should delegate to LengthUnit extension methods.");
    }

    [Test]
    public void GivenRefactoredLength_WhenAddWithTargetUnit_ThenShouldDelegateToUnit()
    {
        Length feet     = new(1.0,  LengthUnit.Feet);
        Length inches   = new(12.0, LengthUnit.Inches);
        Length result   = feet.Add(inches, LengthUnit.Yards);
        Length expected = new(0.667, LengthUnit.Yards);
        Assert.That(result.Equals(expected), Is.True,
            "Refactored Add(Length, LengthUnit) should delegate to LengthUnit methods.");
    }

    // round-trip conversion tests to verify consistency of refactored methods

    [Test]
    public void GivenFeetToInchesAndBack_WhenRefactoredConvert_ThenShouldPreserveValue()
    {
        double original   = 3.0;
        double toInches   = Length.Convert(original, LengthUnit.Feet,   LengthUnit.Inches);
        double backToFeet = Length.Convert(toInches,  LengthUnit.Inches, LengthUnit.Feet);
        Assert.That(backToFeet, Is.EqualTo(original).Within(Epsilon),
            "Round-trip Feet->Inches->Feet should preserve original value.");
    }

    [Test]
    public void GivenYardsToInchesAndBack_WhenRefactoredConvert_ThenShouldPreserveValue()
    {
        double original    = 2.0;
        double toInches    = Length.Convert(original, LengthUnit.Yards,  LengthUnit.Inches);
        double backToYards = Length.Convert(toInches,  LengthUnit.Inches, LengthUnit.Yards);
        Assert.That(backToYards, Is.EqualTo(original).Within(Epsilon),
            "Round-trip Yards->Inches->Yards should preserve original value.");
    }
}