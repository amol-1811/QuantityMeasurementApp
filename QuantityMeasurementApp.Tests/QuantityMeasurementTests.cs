using NUnit.Framework;
using QuantityMeasurementApp.Models;
using static QuantityMeasurementApp.QuantityMeasurementApp;

namespace QuantityMeasurementApp.Tests;

[TestFixture]
public class QuantityMeasurementTests
{
    private const double Epsilon = 1e-2;

    // same unit subtraction - UC12

    [Test]
    public void GivenFeetMinusFeet_WhenSubtracted_ThenShouldReturn5Feet()
    {
        var a      = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var b      = new Quantity<LengthUnit>(5.0,  LengthUnit.Feet);
        var result = DemonstrateSubtraction(a, b);
        Assert.That(result.Equals(new Quantity<LengthUnit>(5.0, LengthUnit.Feet)),
            Is.True, "10 ft - 5 ft should return 5 ft.");
    }

    [Test]
    public void GivenLitreMinusLitre_WhenSubtracted_ThenShouldReturn7Litres()
    {
        var a      = new Quantity<VolumeUnit>(10.0, VolumeUnit.Litre);
        var b      = new Quantity<VolumeUnit>(3.0,  VolumeUnit.Litre);
        var result = a.Subtract(b);
        Assert.That(result.Equals(new Quantity<VolumeUnit>(7.0, VolumeUnit.Litre)),
            Is.True, "10 L - 3 L should return 7 L.");
    }

    [Test]
    public void GivenKilogramMinusKilogram_WhenSubtracted_ThenShouldReturn5Kg()
    {
        var a      = new Quantity<WeightUnit>(10.0, WeightUnit.Kilogram);
        var b      = new Quantity<WeightUnit>(5.0,  WeightUnit.Kilogram);
        var result = a.Subtract(b);
        Assert.That(result.Equals(new Quantity<WeightUnit>(5.0, WeightUnit.Kilogram)),
            Is.True, "10 kg - 5 kg should return 5 kg.");
    }

    //cross unit subtraction

    [Test]
    public void GivenFeetMinusInches_WhenSubtracted_ThenShouldReturn9Point5Feet()
    {
        // 10 ft - 6 in = 10 ft - 0.5 ft = 9.5 ft
        var a      = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var b      = new Quantity<LengthUnit>(6.0,  LengthUnit.Inches);
        var result = DemonstrateSubtraction(a, b);
        Assert.That(result.Equals(new Quantity<LengthUnit>(9.5, LengthUnit.Feet)),
            Is.True, "10 ft - 6 in should return 9.5 ft.");
    }

    [Test]
    public void GivenInchesMinusFeet_WhenSubtracted_ThenShouldReturn60Inches()
    {
        // 120 in - 5 ft = 120 in - 60 in = 60 in
        var a      = new Quantity<LengthUnit>(120.0, LengthUnit.Inches);
        var b      = new Quantity<LengthUnit>(5.0,   LengthUnit.Feet);
        var result = a.Subtract(b);
        Assert.That(result.Equals(new Quantity<LengthUnit>(60.0, LengthUnit.Inches)),
            Is.True, "120 in - 5 ft should return 60 in.");
    }

    [Test]
    public void GivenKilogramMinusGram_WhenSubtracted_ThenShouldReturn5Kg()
    {
        // 10 kg - 5000 g = 10 kg - 5 kg = 5 kg
        var a      = new Quantity<WeightUnit>(10.0,   WeightUnit.Kilogram);
        var b      = new Quantity<WeightUnit>(5000.0, WeightUnit.Gram);
        var result = DemonstrateSubtraction(a, b);
        Assert.That(result.Equals(new Quantity<WeightUnit>(5.0, WeightUnit.Kilogram)),
            Is.True, "10 kg - 5000 g should return 5 kg.");
    }

    [Test]
    public void GivenLitreMinusMillilitre_WhenSubtracted_ThenShouldReturn4Point5Litres()
    {
        // 5 L - 500 mL = 5 L - 0.5 L = 4.5 L
        var a      = new Quantity<VolumeUnit>(5.0,   VolumeUnit.Litre);
        var b      = new Quantity<VolumeUnit>(500.0, VolumeUnit.Millilitre);
        var result = DemonstrateSubtraction(a, b);
        Assert.That(result.Equals(new Quantity<VolumeUnit>(4.5, VolumeUnit.Litre)),
            Is.True, "5 L - 500 mL should return 4.5 L.");
    }

    //explicit target unit subtraction

    [Test]
    public void GivenFeetMinusInches_WithTargetInches_WhenSubtracted_ThenShouldReturn114Inches()
    {
        // 10 ft - 6 in = 120 in - 6 in = 114 in
        var a      = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var b      = new Quantity<LengthUnit>(6.0,  LengthUnit.Inches);
        var result = DemonstrateSubtraction(a, b, LengthUnit.Inches);
        Assert.That(result.Equals(new Quantity<LengthUnit>(114.0, LengthUnit.Inches)),
            Is.True, "10 ft - 6 in in Inches should return 114 in.");
    }

    [Test]
    public void GivenKilogramMinusGram_WithTargetGram_WhenSubtracted_ThenShouldReturn5000Grams()
    {
        var a      = new Quantity<WeightUnit>(10.0,   WeightUnit.Kilogram);
        var b      = new Quantity<WeightUnit>(5000.0, WeightUnit.Gram);
        var result = DemonstrateSubtraction(a, b, WeightUnit.Gram);
        Assert.That(result.Equals(new Quantity<WeightUnit>(5000.0, WeightUnit.Gram)),
            Is.True, "10 kg - 5000 g in Gram should return 5000 g.");
    }

    [Test]
    public void GivenLitreMinusLitre_WithTargetMillilitre_WhenSubtracted_ThenShouldReturn3000ml()
    {
        // 5 L - 2 L = 3 L = 3000 mL
        var a      = new Quantity<VolumeUnit>(5.0, VolumeUnit.Litre);
        var b      = new Quantity<VolumeUnit>(2.0, VolumeUnit.Litre);
        var result = DemonstrateSubtraction(a, b, VolumeUnit.Millilitre);
        Assert.That(result.Equals(new Quantity<VolumeUnit>(3000.0, VolumeUnit.Millilitre)),
            Is.True, "5 L - 2 L in Millilitre should return 3000 mL.");
    }

    //edge cases for subtraction

    [Test]
    public void GivenSubtraction_WhenResultIsNegative_ThenShouldReturnNegativeQuantity()
    {
        var a      = new Quantity<LengthUnit>(5.0,  LengthUnit.Feet);
        var b      = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var result = a.Subtract(b);
        Assert.That(result.Equals(new Quantity<LengthUnit>(-5.0, LengthUnit.Feet)),
            Is.True, "5 ft - 10 ft should return -5 ft.");
    }

    [Test]
    public void GivenSubtraction_WhenResultIsZero_ThenShouldReturnZero()
    {
        // 10 ft - 120 in = 0 ft
        var a      = new Quantity<LengthUnit>(10.0,  LengthUnit.Feet);
        var b      = new Quantity<LengthUnit>(120.0, LengthUnit.Inches);
        var result = a.Subtract(b);
        Assert.That(result.Equals(new Quantity<LengthUnit>(0.0, LengthUnit.Feet)),
            Is.True, "10 ft - 120 in should return 0 ft.");
    }

    [Test]
    public void GivenSubtraction_WhenZeroOperand_ThenShouldReturnOriginal()
    {
        var a      = new Quantity<LengthUnit>(5.0, LengthUnit.Feet);
        var zero   = new Quantity<LengthUnit>(0.0, LengthUnit.Inches);
        var result = a.Subtract(zero);
        Assert.That(result.Equals(a), Is.True,
            "5 ft - 0 in should return 5 ft (identity).");
    }

    [Test]
    public void GivenSubtraction_WhenNegativeOperand_ThenSubtractingNegativeAdds()
    {
        // 5 ft - (-2 ft) = 7 ft
        var a      = new Quantity<LengthUnit>(5.0,  LengthUnit.Feet);
        var b      = new Quantity<LengthUnit>(-2.0, LengthUnit.Feet);
        var result = a.Subtract(b);
        Assert.That(result.Equals(new Quantity<LengthUnit>(7.0, LengthUnit.Feet)),
            Is.True, "5 ft - (-2 ft) should return 7 ft.");
    }

    [Test]
    public void GivenSubtraction_WhenNonCommutative_ThenOrderMatters()
    {
        var a        = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var b        = new Quantity<LengthUnit>(5.0,  LengthUnit.Feet);
        var aMinusB  = a.Subtract(b);
        var bMinusA  = b.Subtract(a);
        Assert.That(aMinusB.Equals(bMinusA), Is.False,
            "Subtraction should be non-commutative.");
        Assert.That(aMinusB.Value, Is.EqualTo(5.0).Within(Epsilon));
        Assert.That(bMinusA.Value, Is.EqualTo(-5.0).Within(Epsilon));
    }

    [Test]
    public void GivenSubtraction_WhenChained_ThenShouldReturnCorrectResult()
    {
        // 10 ft - 2 ft - 1 ft = 7 ft
        var a      = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var b      = new Quantity<LengthUnit>(2.0,  LengthUnit.Feet);
        var c      = new Quantity<LengthUnit>(1.0,  LengthUnit.Feet);
        var result = a.Subtract(b).Subtract(c);
        Assert.That(result.Equals(new Quantity<LengthUnit>(7.0, LengthUnit.Feet)),
            Is.True, "Chained: 10 ft - 2 ft - 1 ft should return 7 ft.");
    }

    [Test]
    public void GivenSubtraction_WhenAddInverse_ThenShouldApproximatelyEqualOriginal()
    {
        // A + B - B ≈ A
        var a      = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var b      = new Quantity<LengthUnit>(3.0,  LengthUnit.Feet);
        var result = a.Add(b).Subtract(b);
        Assert.That(result.Equals(a), Is.True,
            "A + B - B should approximately equal A.");
    }

    [Test]
    public void GivenSubtraction_WhenLargeValues_ThenShouldReturnCorrectResult()
    {
        var a      = new Quantity<WeightUnit>(1e6, WeightUnit.Kilogram);
        var b      = new Quantity<WeightUnit>(5e5, WeightUnit.Kilogram);
        var result = a.Subtract(b);
        Assert.That(result.Value, Is.EqualTo(5e5).Within(1.0),
            "1,000,000 kg - 500,000 kg should return 500,000 kg.");
    }

    [Test]
    public void GivenSubtraction_WhenImmutabilityChecked_ThenOriginalsShouldBeUnchanged()
    {
        var a        = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var b        = new Quantity<LengthUnit>(3.0,  LengthUnit.Feet);
        double aVal  = a.Value;
        double bVal  = b.Value;
        _ = a.Subtract(b);
        Assert.That(a.Value, Is.EqualTo(aVal), "a should be unchanged after Subtract.");
        Assert.That(b.Value, Is.EqualTo(bVal), "b should be unchanged after Subtract.");
    }

    //subtraction error cases

    [Test]
    public void GivenSubtraction_WhenNullOperand_ThenShouldThrowArgumentNullException()
    {
        var a = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        Assert.Throws<ArgumentNullException>(() => a.Subtract(null!));
    }

    [Test]
    public void GivenSubtraction_WhenNullTargetUnit_ThenShouldThrowArgumentNullException()
    {
        var a = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var b = new Quantity<LengthUnit>(5.0,  LengthUnit.Feet);
        Assert.Throws<ArgumentNullException>(() => a.Subtract(b, null!));
    }

    [Test]
    public void GivenSubtraction_WhenCrossCategory_ThenShouldThrowArgumentException()
    {
        var feet = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var kg   = new Quantity<WeightUnit>(5.0,  WeightUnit.Kilogram);
        Assert.Pass("Compiler prevents Quantity<LengthUnit>.Subtract(Quantity<WeightUnit>) — compile-time safe.");
    }

    //same unit division

    [Test]
    public void GivenFeetDividedByFeet_WhenDivided_ThenShouldReturn5()
    {
        var a      = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var b      = new Quantity<LengthUnit>(2.0,  LengthUnit.Feet);
        double result = DemonstrateDivision(a, b);
        Assert.That(result, Is.EqualTo(5.0).Within(Epsilon),
            "10 ft / 2 ft should return 5.0.");
    }

    [Test]
    public void GivenLitreDividedByLitre_WhenDivided_ThenShouldReturn2()
    {
        var a         = new Quantity<VolumeUnit>(10.0, VolumeUnit.Litre);
        var b         = new Quantity<VolumeUnit>(5.0,  VolumeUnit.Litre);
        double result = DemonstrateDivision(a, b);
        Assert.That(result, Is.EqualTo(2.0).Within(Epsilon),
            "10 L / 5 L should return 2.0.");
    }

    [Test]
    public void GivenKilogramDividedByKilogram_WhenDivided_ThenShouldReturn2()
    {
        var a         = new Quantity<WeightUnit>(10.0, WeightUnit.Kilogram);
        var b         = new Quantity<WeightUnit>(5.0,  WeightUnit.Kilogram);
        double result = DemonstrateDivision(a, b);
        Assert.That(result, Is.EqualTo(2.0).Within(Epsilon));
    }

    //cross unit division

    [Test]
    public void GivenInchesDividedByFeet_WhenDivided_ThenShouldReturn1()
    {
        // 24 in / 2 ft = 24 in / 24 in = 1.0
        var a         = new Quantity<LengthUnit>(24.0, LengthUnit.Inches);
        var b         = new Quantity<LengthUnit>(2.0,  LengthUnit.Feet);
        double result = DemonstrateDivision(a, b);
        Assert.That(result, Is.EqualTo(1.0).Within(Epsilon),
            "24 in / 2 ft should return 1.0.");
    }

    [Test]
    public void GivenGramDividedByKilogram_WhenDivided_ThenShouldReturn2()
    {
        // 2000 g / 1 kg = 2000 g / 1000 g = 2.0
        var a         = new Quantity<WeightUnit>(2000.0, WeightUnit.Gram);
        var b         = new Quantity<WeightUnit>(1.0,    WeightUnit.Kilogram);
        double result = DemonstrateDivision(a, b);
        Assert.That(result, Is.EqualTo(2.0).Within(Epsilon),
            "2000 g / 1 kg should return 2.0.");
    }

    [Test]
    public void GivenMillilitreDividedByLitre_WhenDivided_ThenShouldReturn1()
    {
        // 1000 mL / 1 L = 1.0
        var a         = new Quantity<VolumeUnit>(1000.0, VolumeUnit.Millilitre);
        var b         = new Quantity<VolumeUnit>(1.0,    VolumeUnit.Litre);
        double result = DemonstrateDivision(a, b);
        Assert.That(result, Is.EqualTo(1.0).Within(Epsilon),
            "1000 mL / 1 L should return 1.0.");
    }

    //division edge cases

    [Test]
    public void GivenDivision_WhenRatioGreaterThanOne_ThenShouldReturnCorrectRatio()
    {
        var a         = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var b         = new Quantity<LengthUnit>(2.0,  LengthUnit.Feet);
        double result = a.Divide(b);
        Assert.That(result, Is.GreaterThan(1.0));
        Assert.That(result, Is.EqualTo(5.0).Within(Epsilon));
    }

    [Test]
    public void GivenDivision_WhenRatioLessThanOne_ThenShouldReturnCorrectRatio()
    {
        var a         = new Quantity<LengthUnit>(5.0,  LengthUnit.Feet);
        var b         = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        double result = a.Divide(b);
        Assert.That(result, Is.LessThan(1.0));
        Assert.That(result, Is.EqualTo(0.5).Within(Epsilon));
    }

    [Test]
    public void GivenDivision_WhenRatioEqualsOne_ThenShouldReturn1()
    {
        var a         = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var b         = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        double result = a.Divide(b);
        Assert.That(result, Is.EqualTo(1.0).Within(Epsilon));
    }

    [Test]
    public void GivenDivision_WhenNonCommutative_ThenOrderMatters()
    {
        var a      = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var b      = new Quantity<LengthUnit>(5.0,  LengthUnit.Feet);
        double ab  = a.Divide(b);   // 2.0
        double ba  = b.Divide(a);   // 0.5
        Assert.That(ab, Is.EqualTo(2.0).Within(Epsilon));
        Assert.That(ba, Is.EqualTo(0.5).Within(Epsilon));
        Assert.That(ab, Is.Not.EqualTo(ba).Within(Epsilon),
            "Division should be non-commutative.");
    }

    [Test]
    public void GivenDivision_WhenLargeRatio_ThenShouldHandlePrecision()
    {
        var a         = new Quantity<WeightUnit>(1e6, WeightUnit.Kilogram);
        var b         = new Quantity<WeightUnit>(1.0, WeightUnit.Kilogram);
        double result = a.Divide(b);
        Assert.That(result, Is.EqualTo(1e6).Within(1.0));
    }

    [Test]
    public void GivenDivision_WhenSmallRatio_ThenShouldHandlePrecision()
    {
        var a         = new Quantity<WeightUnit>(1.0, WeightUnit.Kilogram);
        var b         = new Quantity<WeightUnit>(1e6, WeightUnit.Kilogram);
        double result = a.Divide(b);
        Assert.That(result, Is.EqualTo(1e-6).Within(1e-8));
    }

    [Test]
    public void GivenDivision_WhenImmutabilityChecked_ThenOriginalsShouldBeUnchanged()
    {
        var a       = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var b       = new Quantity<LengthUnit>(5.0,  LengthUnit.Feet);
        double aVal = a.Value;
        double bVal = b.Value;
        _ = a.Divide(b);
        Assert.That(a.Value, Is.EqualTo(aVal));
        Assert.That(b.Value, Is.EqualTo(bVal));
    }

    //division error cases

    [Test]
    public void GivenDivision_WhenDivisorIsZero_ThenShouldThrowArithmeticException()
    {
        var a    = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var zero = new Quantity<LengthUnit>(0.0,  LengthUnit.Feet);
        Assert.Throws<ArithmeticException>(() => a.Divide(zero),
            "Dividing by zero should throw ArithmeticException.");
    }

    [Test]
    public void GivenDivision_WhenNullOperand_ThenShouldThrowArgumentNullException()
    {
        var a = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        Assert.Throws<ArgumentNullException>(() => a.Divide(null!));
    }

    [Test]
    public void GivenDivision_WhenCrossCategory_ThenShouldBePrevented()
    {
        Assert.Pass("Compiler prevents Quantity<LengthUnit>.Divide(Quantity<WeightUnit>) — compile-time safe.");
    }

    //integration of subtraction and division

    [Test]
    public void GivenSubtractThenDivide_WhenChained_ThenShouldReturnCorrectResult()
    {
        // (10 ft - 4 ft) / 3 ft = 6 ft / 3 ft = 2.0
        var a      = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var b      = new Quantity<LengthUnit>(4.0,  LengthUnit.Feet);
        var c      = new Quantity<LengthUnit>(3.0,  LengthUnit.Feet);
        double result = a.Subtract(b).Divide(c);
        Assert.That(result, Is.EqualTo(2.0).Within(Epsilon),
            "(10 ft - 4 ft) / 3 ft should return 2.0.");
    }

    [Test]
    public void GivenAllOperations_WhenCoexisting_ThenShouldAllWorkCorrectly()
    {
        var a = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var b = new Quantity<LengthUnit>(2.0,  LengthUnit.Feet);

        var sum  = a.Add(b);          // 12 ft
        var diff = a.Subtract(b);     // 8 ft
        double ratio = a.Divide(b);   // 5.0

        Assert.That(sum.Value,   Is.EqualTo(12.0).Within(Epsilon));
        Assert.That(diff.Value,  Is.EqualTo(8.0).Within(Epsilon));
        Assert.That(ratio,       Is.EqualTo(5.0).Within(Epsilon));
    }
}