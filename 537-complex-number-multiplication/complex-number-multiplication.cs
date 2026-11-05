public class Solution
{
    public string ComplexNumberMultiply(string num1, string num2)
    {
        var complex1 = Complex.Parse(num1);
        var complex2 = Complex.Parse(num2);
        var product = complex1 * complex2;
        return product.ToString();
    }
}

public readonly record struct Complex(int Real, int Imaginary)
{
    public static Complex Parse(ReadOnlySpan<char> s)
    {
        var plus = s.IndexOf('+');
        var real = int.Parse(s[..plus++]);
        var imag = int.Parse(s[plus..^1]);
        return new Complex(real, imag);
    }

    public static Complex operator *(Complex a, Complex b)
    {
        var real = a.Real * b.Real - a.Imaginary * b.Imaginary;
        var imag = a.Real * b.Imaginary + a.Imaginary * b.Real;
        return new Complex(real, imag);
    }

    public override string ToString() => $"{Real}+{Imaginary}i";
}