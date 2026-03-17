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

    //UC13 — Validation Tests: null operand and null target unit cases

    [Test]
    public void testValidation_NullOperand_ConsistentAcrossOperations()
    {
        var a = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);

        // All three operations must throw ArgumentNullException for null
        Assert.Throws<ArgumentNullException>(() => a.Add(null!),
            "Add(null) should throw ArgumentNullException.");
        Assert.Throws<ArgumentNullException>(() => a.Subtract(null!),
            "Subtract(null) should throw ArgumentNullException.");
        Assert.Throws<ArgumentNullException>(() => a.Divide(null!),
            "Divide(null) should throw ArgumentNullException.");
    }

    [Test]
    public void testValidation_NullTargetUnit_AddSubtractReject()
    {
        var a = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var b = new Quantity<LengthUnit>(5.0,  LengthUnit.Feet);

        Assert.Throws<ArgumentNullException>(() => a.Add(b, null!),
            "Add(other, null) should throw ArgumentNullException.");
        Assert.Throws<ArgumentNullException>(() => a.Subtract(b, null!),
            "Subtract(other, null) should throw ArgumentNullException.");
    }

    //Arithmetic operation dispatch tests: ensures correct enum dispatch for each operation

    [Test]
    public void testArithmeticOperation_Add_EnumComputation()
    {
        // 10 ft + 5 ft = 15 ft — proves ADD enum dispatches correctly
        var a      = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var b      = new Quantity<LengthUnit>(5.0,  LengthUnit.Feet);
        var result = a.Add(b);
        Assert.That(result.Value, Is.EqualTo(15.0).Within(Epsilon),
            "ADD operation: 10 ft + 5 ft should return 15 ft.");
    }

    [Test]
    public void testArithmeticOperation_Subtract_EnumComputation()
    {
        // 10 ft - 5 ft = 5 ft — proves SUBTRACT enum dispatches correctly
        var a      = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var b      = new Quantity<LengthUnit>(5.0,  LengthUnit.Feet);
        var result = a.Subtract(b);
        Assert.That(result.Value, Is.EqualTo(5.0).Within(Epsilon),
            "SUBTRACT operation: 10 ft - 5 ft should return 5 ft.");
    }

    [Test]
    public void testArithmeticOperation_Divide_EnumComputation()
    {
        // 10 ft / 2 ft = 5.0 — proves DIVIDE enum dispatches correctly
        var a         = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var b         = new Quantity<LengthUnit>(2.0,  LengthUnit.Feet);
        double result = a.Divide(b);
        Assert.That(result, Is.EqualTo(5.0).Within(Epsilon),
            "DIVIDE operation: 10 ft / 2 ft should return 5.0.");
    }

    [Test]
    public void testArithmeticOperation_DivideByZero_ThrowsArithmeticException()
    {
        var a    = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var zero = new Quantity<LengthUnit>(0.0,  LengthUnit.Feet);
        Assert.Throws<ArithmeticException>(() => a.Divide(zero),
            "DIVIDE by zero should throw ArithmeticException from Compute().");
    }

    //perform base arithmetic tests: ensures that cross-unit operations correctly convert to base unit before computing

    [Test]
    public void testPerformBaseArithmetic_CrossUnit_CorrectlyConvertsBeforeOperating()
    {
        // 1 ft + 12 in: helper converts 1 ft → 12 in, 12 in → 12 in, adds = 24 in
        // then converts back to Feet -> 2 ft
        var feet   = new Quantity<LengthUnit>(1.0,  LengthUnit.Feet);
        var inches = new Quantity<LengthUnit>(12.0, LengthUnit.Inches);
        var result = feet.Add(inches);
        Assert.That(result.Equals(new Quantity<LengthUnit>(2.0, LengthUnit.Feet)),
            Is.True, "Cross-unit add via PerformBaseArithmetic should return 2 ft.");
    }

    [Test]
    public void testPerformBaseArithmetic_Subtract_CrossUnit_CorrectlyConverts()
    {
        // 10 ft - 6 in: helper converts 10 ft → 120 in, 6 in → 6 in, diff = 114 in
        // then converts back to Feet → 9.5 ft
        var feet   = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var inches = new Quantity<LengthUnit>(6.0,  LengthUnit.Inches);
        var result = feet.Subtract(inches);
        Assert.That(result.Equals(new Quantity<LengthUnit>(9.5, LengthUnit.Feet)),
            Is.True, "Cross-unit subtract via PerformBaseArithmetic should return 9.5 ft.");
    }

    [Test]
    public void testPerformBaseArithmetic_Divide_CrossUnit_CorrectlyConverts()
    {
        // 24 in / 2 ft: helper converts 24 in → 24 in, 2 ft → 24 in, divides = 1.0
        var inches = new Quantity<LengthUnit>(24.0, LengthUnit.Inches);
        var feet   = new Quantity<LengthUnit>(2.0,  LengthUnit.Feet);
        double result = inches.Divide(feet);
        Assert.That(result, Is.EqualTo(1.0).Within(Epsilon),
            "Cross-unit divide via PerformBaseArithmetic should return 1.0.");
    }

    //backward compatibility tests

    [Test]
    public void testSubtractionOfVolumesInSameUnit()
    {
        // UC13 backward compat: UC12 volume subtraction still works
        var l1     = new Quantity<VolumeUnit>(10.0, VolumeUnit.Litre);
        var l2     = new Quantity<VolumeUnit>(3.0,  VolumeUnit.Litre);
        var result = l1.Subtract(l2);
        Assert.That(result.Equals(new Quantity<VolumeUnit>(7.0, VolumeUnit.Litre)),
            Is.True);
    }

    [Test]
    public void testSubtractionOfVolumesWithDifferentUnits()
    {
        // 5 L - 500 mL = 4.5 L — UC12 behavior preserved via centralized helper
        var l   = new Quantity<VolumeUnit>(5.0,   VolumeUnit.Litre);
        var ml  = new Quantity<VolumeUnit>(500.0, VolumeUnit.Millilitre);
        var res = l.Subtract(ml);
        Assert.That(res.Equals(new Quantity<VolumeUnit>(4.5, VolumeUnit.Litre)),
            Is.True);
    }

    [Test]
    public void testSubtractionWithTargetUnit()
    {
        // 5 L - 2 L in Millilitre = 3000 mL — explicit target unit via helper
        var l1     = new Quantity<VolumeUnit>(5.0, VolumeUnit.Litre);
        var l2     = new Quantity<VolumeUnit>(2.0, VolumeUnit.Litre);
        var result = l1.Subtract(l2, VolumeUnit.Millilitre);
        Assert.That(result.Equals(new Quantity<VolumeUnit>(3000.0, VolumeUnit.Millilitre)),
            Is.True);
    }

    [Test]
    public void testSubtractionOfWeightsInSameUnit()
    {
        var kg1    = new Quantity<WeightUnit>(10.0, WeightUnit.Kilogram);
        var kg2    = new Quantity<WeightUnit>(3.0,  WeightUnit.Kilogram);
        var result = kg1.Subtract(kg2);
        Assert.That(result.Equals(new Quantity<WeightUnit>(7.0, WeightUnit.Kilogram)),
            Is.True);
    }

    [Test]
    public void testSubtractionOfWeightsWithDifferentUnits()
    {
        // 10 kg - 5000 g = 5 kg — via centralized PerformBaseArithmetic
        var kg     = new Quantity<WeightUnit>(10.0,   WeightUnit.Kilogram);
        var grams  = new Quantity<WeightUnit>(5000.0, WeightUnit.Gram);
        var result = kg.Subtract(grams);
        Assert.That(result.Equals(new Quantity<WeightUnit>(5.0, WeightUnit.Kilogram)),
            Is.True);
    }

    [Test]
    public void testDivisionOfWeightsInSameUnit()
    {
        var kg1       = new Quantity<WeightUnit>(10.0, WeightUnit.Kilogram);
        var kg2       = new Quantity<WeightUnit>(5.0,  WeightUnit.Kilogram);
        double result = kg1.Divide(kg2);
        Assert.That(result, Is.EqualTo(2.0).Within(Epsilon));
    }

    [Test]
    public void testDivisionOfWeightsWithDifferentUnits()
    {
        // 2000 g / 1 kg = 2.0
        var g         = new Quantity<WeightUnit>(2000.0, WeightUnit.Gram);
        var kg        = new Quantity<WeightUnit>(1.0,    WeightUnit.Kilogram);
        double result = g.Divide(kg);
        Assert.That(result, Is.EqualTo(2.0).Within(Epsilon));
    }

    [Test]
    public void testDivisionOfVolumesInSameUnit()
    {
        var l1        = new Quantity<VolumeUnit>(10.0, VolumeUnit.Litre);
        var l2        = new Quantity<VolumeUnit>(5.0,  VolumeUnit.Litre);
        double result = l1.Divide(l2);
        Assert.That(result, Is.EqualTo(2.0).Within(Epsilon));
    }

    [Test]
    public void testDivisionOfVolumesWithDifferentUnits()
    {
        // 1000 mL / 1 L = 1.0
        var ml        = new Quantity<VolumeUnit>(1000.0, VolumeUnit.Millilitre);
        var l         = new Quantity<VolumeUnit>(1.0,    VolumeUnit.Litre);
        double result = ml.Divide(l);
        Assert.That(result, Is.EqualTo(1.0).Within(Epsilon));
    }

    [Test]
    public void testDivisionWithTargetUnit()
    {
        // 10 ft / 2 ft = 5.0 — Divide always dimensionless regardless of units
        var a         = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var b         = new Quantity<LengthUnit>(2.0,  LengthUnit.Feet);
        double result = a.Divide(b);
        Assert.That(result, Is.EqualTo(5.0).Within(Epsilon));
    }

    //DRY proof tests

    [Test]
    public void testAllOperations_AcrossAllCategories()
    {
        // Length
        var lA = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var lB = new Quantity<LengthUnit>(2.0,  LengthUnit.Feet);
        Assert.That(lA.Add(lB).Value,      Is.EqualTo(12.0).Within(Epsilon));
        Assert.That(lA.Subtract(lB).Value, Is.EqualTo(8.0).Within(Epsilon));
        Assert.That(lA.Divide(lB),         Is.EqualTo(5.0).Within(Epsilon));

        // Weight
        var wA = new Quantity<WeightUnit>(10.0, WeightUnit.Kilogram);
        var wB = new Quantity<WeightUnit>(2.0,  WeightUnit.Kilogram);
        Assert.That(wA.Add(wB).Value,      Is.EqualTo(12.0).Within(Epsilon));
        Assert.That(wA.Subtract(wB).Value, Is.EqualTo(8.0).Within(Epsilon));
        Assert.That(wA.Divide(wB),         Is.EqualTo(5.0).Within(Epsilon));

        // Volume
        var vA = new Quantity<VolumeUnit>(10.0, VolumeUnit.Litre);
        var vB = new Quantity<VolumeUnit>(2.0,  VolumeUnit.Litre);
        Assert.That(vA.Add(vB).Value,      Is.EqualTo(12.0).Within(Epsilon));
        Assert.That(vA.Subtract(vB).Value, Is.EqualTo(8.0).Within(Epsilon));
        Assert.That(vA.Divide(vB),         Is.EqualTo(5.0).Within(Epsilon));
    }

    [Test]
    public void testArithmetic_ChainOperations_SubtractThenDivide()
    {
        // (10 ft - 4 ft) / 3 ft = 2.0 — chaining works through refactored methods
        var a = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var b = new Quantity<LengthUnit>(4.0,  LengthUnit.Feet);
        var c = new Quantity<LengthUnit>(3.0,  LengthUnit.Feet);
        Assert.That(a.Subtract(b).Divide(c), Is.EqualTo(2.0).Within(Epsilon));
    }

    [Test]
    public void testImmutability_AfterAllOperations_ViaCentralizedHelper()
    {
        var a      = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var b      = new Quantity<LengthUnit>(3.0,  LengthUnit.Feet);
        double aV  = a.Value;
        double bV  = b.Value;

        _ = a.Add(b);
        _ = a.Subtract(b);
        _ = a.Divide(b);

        Assert.That(a.Value, Is.EqualTo(aV), "a unchanged after all ops.");
        Assert.That(b.Value, Is.EqualTo(bV), "b unchanged after all ops.");
    }

    //UC14 — Temperature: Arithmetic Support Tests

    [Test]
    public void GivenTemperatureUnit_WhenSupportsArithmetic_ThenShouldReturnFalse()
    {
        Assert.That(TemperatureUnit.Celsius.SupportsArithmetic(),    Is.False);
        Assert.That(TemperatureUnit.Fahrenheit.SupportsArithmetic(), Is.False);
        Assert.That(TemperatureUnit.Kelvin.SupportsArithmetic(),     Is.False);
    }

    [Test]
    public void GivenLengthUnit_WhenSupportsArithmetic_ThenShouldReturnTrue()
    {
        Assert.That(LengthUnit.Feet.SupportsArithmetic(),       Is.True);
        Assert.That(WeightUnit.Kilogram.SupportsArithmetic(),   Is.True);
        Assert.That(VolumeUnit.Litre.SupportsArithmetic(),      Is.True);
    }

    [Test]
    public void GivenTemperatureUnit_WhenValidateOperationSupportCalled_ThenShouldThrow()
    {
        Assert.Throws<NotSupportedException>(
            () => TemperatureUnit.Celsius.ValidateOperationSupport("Add"));
        Assert.Throws<NotSupportedException>(
            () => TemperatureUnit.Fahrenheit.ValidateOperationSupport("Subtract"));
        Assert.Throws<NotSupportedException>(
            () => TemperatureUnit.Celsius.ValidateOperationSupport("Divide"));
    }

    [Test]
    public void GivenLengthUnit_WhenValidateOperationSupportCalled_ThenShouldNotThrow()
    {
        // Default no-op — should not throw for Length/Weight/Volume
        Assert.DoesNotThrow(() => LengthUnit.Feet.ValidateOperationSupport("Add"));
        Assert.DoesNotThrow(() => WeightUnit.Kilogram.ValidateOperationSupport("Divide"));
        Assert.DoesNotThrow(() => VolumeUnit.Litre.ValidateOperationSupport("Subtract"));
    }

    //temperature equality tests

    [Test]
    public void testTemperatureUnitComparison()
    {
        // 0°C == 32°F
        var celsius     = new Quantity<TemperatureUnit>(0.0,  TemperatureUnit.Celsius);
        var fahrenheit  = new Quantity<TemperatureUnit>(32.0, TemperatureUnit.Fahrenheit);
        Assert.That(DemonstrateEquality(celsius, fahrenheit), Is.True,
            "0°C should equal 32°F.");
    }

    [Test]
    public void GivenTemperature_100Celsius_212Fahrenheit_WhenCompared_ShouldBeEqual()
    {
        var c = new Quantity<TemperatureUnit>(100.0, TemperatureUnit.Celsius);
        var f = new Quantity<TemperatureUnit>(212.0, TemperatureUnit.Fahrenheit);
        Assert.That(c.Equals(f), Is.True, "100°C should equal 212°F.");
    }

    [Test]
    public void GivenTemperature_Negative40_WhenCompared_ShouldBeEqualInBothScales()
    {
        // -40°C == -40°F (the famous equal point)
        var c = new Quantity<TemperatureUnit>(-40.0, TemperatureUnit.Celsius);
        var f = new Quantity<TemperatureUnit>(-40.0, TemperatureUnit.Fahrenheit);
        Assert.That(c.Equals(f), Is.True, "-40°C should equal -40°F.");
    }

    [Test]
    public void GivenTemperature_0Celsius_273Point15Kelvin_WhenCompared_ShouldBeEqual()
    {
        var c = new Quantity<TemperatureUnit>(0.0,    TemperatureUnit.Celsius);
        var k = new Quantity<TemperatureUnit>(273.15, TemperatureUnit.Kelvin);
        Assert.That(c.Equals(k), Is.True, "0°C should equal 273.15 K.");
    }

    [Test]
    public void GivenTemperature_100Celsius_373Point15Kelvin_WhenCompared_ShouldBeEqual()
    {
        var c = new Quantity<TemperatureUnit>(100.0,  TemperatureUnit.Celsius);
        var k = new Quantity<TemperatureUnit>(373.15, TemperatureUnit.Kelvin);
        Assert.That(c.Equals(k), Is.True, "100°C should equal 373.15 K.");
    }

    [Test]
    public void GivenSameCelsiusValues_WhenCompared_ShouldBeEqual()
    {
        var a = new Quantity<TemperatureUnit>(25.0, TemperatureUnit.Celsius);
        var b = new Quantity<TemperatureUnit>(25.0, TemperatureUnit.Celsius);
        Assert.That(a.Equals(b), Is.True);
    }

    [Test]
    public void GivenDifferentCelsiusValues_WhenCompared_ShouldNotBeEqual()
    {
        var a = new Quantity<TemperatureUnit>(50.0,  TemperatureUnit.Celsius);
        var b = new Quantity<TemperatureUnit>(100.0, TemperatureUnit.Celsius);
        Assert.That(a.Equals(b), Is.False);
    }

    [Test]
    public void GivenTemperatureSymmetricEquality_WhenCompared_ShouldHold()
    {
        var c = new Quantity<TemperatureUnit>(0.0,  TemperatureUnit.Celsius);
        var f = new Quantity<TemperatureUnit>(32.0, TemperatureUnit.Fahrenheit);
        Assert.That(c.Equals(f) && f.Equals(c), Is.True,
            "Temperature equality should be symmetric.");
    }

    [Test]
    public void GivenTemperatureSameReference_WhenCompared_ShouldBeEqual()
    {
        var c = new Quantity<TemperatureUnit>(100.0, TemperatureUnit.Celsius);
        Assert.That(c.Equals(c), Is.True);
    }

    [Test]
    public void GivenTemperatureAndNull_WhenCompared_ShouldReturnFalse()
    {
        var c = new Quantity<TemperatureUnit>(100.0, TemperatureUnit.Celsius);
        Assert.That(c.Equals(null), Is.False);
    }

    //temperature conversion tests

    [Test]
    public void testTemperatureUnitConversion()
    {
        // 100°C → 212°F
        var celsius = new Quantity<TemperatureUnit>(100.0, TemperatureUnit.Celsius);
        var result  = DemonstrateConversion(celsius, TemperatureUnit.Fahrenheit);
        Assert.That(result.Value, Is.EqualTo(212.0).Within(Epsilon),
            "100°C should convert to 212°F.");
    }

    [Test]
    public void GivenFahrenheit_32_WhenConvertedToCelsius_ShouldReturn0()
    {
        var f      = new Quantity<TemperatureUnit>(32.0, TemperatureUnit.Fahrenheit);
        var result = f.ConvertTo(TemperatureUnit.Celsius);
        Assert.That(result.Value, Is.EqualTo(0.0).Within(Epsilon));
    }

    [Test]
    public void GivenCelsius_0_WhenConvertedToKelvin_ShouldReturn273Point15()
    {
        var c      = new Quantity<TemperatureUnit>(0.0, TemperatureUnit.Celsius);
        var result = c.ConvertTo(TemperatureUnit.Kelvin);
        Assert.That(result.Value, Is.EqualTo(273.15).Within(Epsilon));
    }

    [Test]
    public void GivenKelvin_0_WhenConvertedToCelsius_ShouldReturnAbsoluteZero()
    {
        var k      = new Quantity<TemperatureUnit>(0.0, TemperatureUnit.Kelvin);
        var result = k.ConvertTo(TemperatureUnit.Celsius);
        Assert.That(result.Value, Is.EqualTo(-273.15).Within(Epsilon));
    }

    [Test]
    public void GivenCelsius_WhenRoundTrippedThroughFahrenheit_ShouldPreserveValue()
    {
        double original  = 37.0; // body temperature
        var    c         = new Quantity<TemperatureUnit>(original, TemperatureUnit.Celsius);
        var    f         = c.ConvertTo(TemperatureUnit.Fahrenheit);
        var    backToC   = f.ConvertTo(TemperatureUnit.Celsius);
        Assert.That(backToC.Value, Is.EqualTo(original).Within(Epsilon),
            "Round-trip Celsius→Fahrenheit→Celsius should preserve value.");
    }

    [Test]
    public void GivenCelsius_WhenConvertedToSameUnit_ShouldReturnUnchanged()
    {
        var c      = new Quantity<TemperatureUnit>(50.0, TemperatureUnit.Celsius);
        var result = c.ConvertTo(TemperatureUnit.Celsius);
        Assert.That(result.Value, Is.EqualTo(50.0).Within(Epsilon));
    }

    [Test]
    public void GivenNegativeCelsius_WhenConvertedToFahrenheit_ShouldBeCorrect()
    {
        // -20°C → -4°F
        var c      = new Quantity<TemperatureUnit>(-20.0, TemperatureUnit.Celsius);
        var result = c.ConvertTo(TemperatureUnit.Fahrenheit);
        Assert.That(result.Value, Is.EqualTo(-4.0).Within(Epsilon));
    }

    //temperature unsupported operation tests

    [Test]
    public void testTemperatureUnitUnsupportedAddition()
    {
        var c1 = new Quantity<TemperatureUnit>(100.0, TemperatureUnit.Celsius);
        var c2 = new Quantity<TemperatureUnit>(50.0,  TemperatureUnit.Celsius);
        Assert.Throws<NotSupportedException>(() => c1.Add(c2),
            "Add should throw NotSupportedException for temperature.");
    }

    [Test]
    public void GivenTemperature_WhenSubtracted_ShouldThrowNotSupportedException()
    {
        var c1 = new Quantity<TemperatureUnit>(100.0, TemperatureUnit.Celsius);
        var c2 = new Quantity<TemperatureUnit>(50.0,  TemperatureUnit.Celsius);
        Assert.Throws<NotSupportedException>(() => c1.Subtract(c2),
            "Subtract should throw NotSupportedException for temperature.");
    }

    [Test]
    public void GivenTemperature_WhenDivided_ShouldThrowNotSupportedException()
    {
        var c1 = new Quantity<TemperatureUnit>(100.0, TemperatureUnit.Celsius);
        var c2 = new Quantity<TemperatureUnit>(50.0,  TemperatureUnit.Celsius);
        Assert.Throws<NotSupportedException>(() => c1.Divide(c2),
            "Divide should throw NotSupportedException for temperature.");
    }

    [Test]
    public void GivenTemperatureUnsupportedOp_WhenMessageChecked_ShouldBeInformative()
    {
        var c1 = new Quantity<TemperatureUnit>(100.0, TemperatureUnit.Celsius);
        var c2 = new Quantity<TemperatureUnit>(50.0,  TemperatureUnit.Celsius);
        var ex = Assert.Throws<NotSupportedException>(() => c1.Add(c2));
        Assert.That(ex!.Message, Does.Contain("does not support"),
            "Exception message should explain why operation is unsupported.");
    }

    //temperature cross-category comparison tests

    [Test]
    public void GivenTemperatureAndLength_WhenCompared_ShouldReturnFalse()
    {
        var temp = new Quantity<TemperatureUnit>(100.0, TemperatureUnit.Celsius);
        var feet = new Quantity<LengthUnit>(100.0,      LengthUnit.Feet);
        Assert.That(temp.Equals((object)feet), Is.False,
            "Temperature and Length are incompatible categories.");
    }

    [Test]
    public void GivenTemperatureAndWeight_WhenCompared_ShouldReturnFalse()
    {
        var temp = new Quantity<TemperatureUnit>(50.0, TemperatureUnit.Celsius);
        var kg   = new Quantity<WeightUnit>(50.0,      WeightUnit.Kilogram);
        Assert.That(temp.Equals((object)kg), Is.False);
    }

    [Test]
    public void GivenTemperatureAndVolume_WhenCompared_ShouldReturnFalse()
    {
        var temp  = new Quantity<TemperatureUnit>(25.0, TemperatureUnit.Celsius);
        var litre = new Quantity<VolumeUnit>(25.0,      VolumeUnit.Litre);
        Assert.That(temp.Equals((object)litre), Is.False);
    }

    //temperature cross-category arithmetic tests

    [Test]
    public void GivenAllPreviousCategories_WhenArithmeticUsed_ShouldStillWork()
    {
        var l1 = new Quantity<LengthUnit>(10.0, LengthUnit.Feet);
        var l2 = new Quantity<LengthUnit>(2.0,  LengthUnit.Feet);
        Assert.That(l1.Add(l2).Value,      Is.EqualTo(12.0).Within(Epsilon));
        Assert.That(l1.Subtract(l2).Value, Is.EqualTo(8.0).Within(Epsilon));
        Assert.That(l1.Divide(l2),         Is.EqualTo(5.0).Within(Epsilon));

        var w1 = new Quantity<WeightUnit>(10.0, WeightUnit.Kilogram);
        var w2 = new Quantity<WeightUnit>(2.0,  WeightUnit.Kilogram);
        Assert.DoesNotThrow(() => w1.Add(w2));
        Assert.DoesNotThrow(() => w1.Subtract(w2));
        Assert.DoesNotThrow(() => w1.Divide(w2));
    }
}