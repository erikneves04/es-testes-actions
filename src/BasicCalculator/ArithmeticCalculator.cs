namespace BasicCalculator;

public class ArithmeticCalculator
{
    public int Add(int left, int right) => left + right;

    public int Subtract(int left, int right) => left - right;

    public int Multiply(int left, int right) => left * right;

    public int Divide(int left, int right)
    {
        if (right == 0)
        {
            throw new DivideByZeroException("Divisor cannot be zero.");
        }

        return left / right;
    }
}
