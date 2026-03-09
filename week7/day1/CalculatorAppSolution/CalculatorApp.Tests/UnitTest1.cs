using NUnit.Framework;

[TestFixture]
public class CalculatorTests
{
    private Calculator calc;

    [SetUp]
    public void Setup()
    {
        calc = new Calculator();
    }

    [Test]
    public void Add_TwoNumbers_ReturnsSum()
    {
        // Arrange
        int a = 5, b = 3;

        // Act
        int result = calc.Add(a, b);

        // Assert
        Assert.That(result, Is.EqualTo(8));
    }

    [Test]
    public void Subtract_TwoNumbers_ReturnsDifference()
    {
        // Arrange
        int a = 10, b = 4;

        // Act
        int result = calc.Subtract(a, b);

        // Assert
        Assert.That(result, Is.EqualTo(6));
    }

    [Test]
    public void Multiply_TwoNumbers_ReturnsProduct()
    {
        // Arrange
        int a = 7, b = 6;

        // Act
        int result = calc.Multiply(a, b);

        // Assert
        Assert.That(result, Is.EqualTo(42));
    }

    [Test]
    public void Divide_ByZero_ThrowsException()
    {
        // Arrange
        int a = 10, b = 0;

        // Act & Assert
        Assert.Throws<DivideByZeroException>(() => calc.Divide(a, b));
    }

    [Test]
    public void Divide_ValidNumbers_ReturnsQuotient()
    {
        // Arrange
        int a = 20, b = 4;

        // Act
        double result = calc.Divide(a, b);

        // Assert
        Assert.That(result, Is.EqualTo(5.0));
    }
}
