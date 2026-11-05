public class Solution
{
    public record struct Complex(int Real, int Imaginary)
    {
        public static Complex Parse(string s)
        {
            var plus = s.IndexOf('+');
            var real = int.Parse(s.AsSpan(..plus));
            var imag = int.Parse(s.AsSpan(++plus..^1));
            return new Complex(real, imag);
        }

        public override string ToString()
        {
            return $"{Real}+{Imaginary}i";
        }

        public static Complex operator *(Complex a, Complex b)
        {
            var real = a.Real * b.Real;
            real -= a.Imaginary * b.Imaginary;

            var imag = a.Real * b.Imaginary;
            imag += b.Real * a.Imaginary;

            return new Complex(real, imag);
        }
    }

    public string ComplexNumberMultiply(string num1, string num2)
    {
        var complex1 = Complex.Parse(num1);
        var complex2 = Complex.Parse(num2);
        var product = complex1 * complex2;
        return product.ToString();
    }
}