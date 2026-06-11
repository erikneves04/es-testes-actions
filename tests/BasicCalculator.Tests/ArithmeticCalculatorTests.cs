using BasicCalculator;

namespace BasicCalculator.Tests;

public class ArithmeticCalculatorTests
{
    private readonly ArithmeticCalculator _calculator = new();

    [Theory]
    [InlineData(2, 3, 5)]
    [InlineData(-1, 1, 0)]
    [InlineData(0, 0, 0)]
    public void Add_ReturnsExpectedSum(int left, int right, int expected)
    {
        Assert.Equal(expected, _calculator.Add(left, right));
    }

    [Fact]
    public void Subtract_ReturnsExpectedDifference()
    {
        Assert.Equal(6, _calculator.Subtract(10, 4));
    }

    [Fact]
    public void Multiply_ReturnsExpectedProduct()
    {
        Assert.Equal(21, _calculator.Multiply(3, 7));
    }

    [Fact]
    public void Divide_ReturnsExpectedQuotient()
    {
        Assert.Equal(5, _calculator.Divide(20, 4));
    }

    [Fact]
    public void Divide_ByZero_ThrowsDivideByZeroException()
    {
        Assert.Throws<DivideByZeroException>(() => _calculator.Divide(10, 0));
    }

    [Fact]
    public void Divide_WithNegativeOperands_ReturnsExpectedQuotient()
    {
        Assert.Equal(-5, _calculator.Divide(-10, 2));
    }
}
