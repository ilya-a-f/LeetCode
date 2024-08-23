using System.Text.RegularExpressions;

public class Solution
{
    public string FractionAddition(string expression)
    {
        var result = Fraction.Zero;

        foreach (var fraction in Parse(expression))
            result += fraction;

        return result.Reduce().ToString();
    }

    private static Regex Regex = new(@"(?<num>[-+]?\d+)/(?<den>\d+)");

    private static IEnumerable<Fraction> Parse(string expression)
    {
        foreach (Match match in Regex.Matches(expression))
        {
            var num = int.Parse(match.Groups["num"].Value);
            var den = int.Parse(match.Groups["den"].Value);
            yield return new Fraction(num, den);
        }
    }
}

public record Fraction(long Num, long Den)
{
    public static Fraction Zero => new Fraction(0, 1);

    public static Fraction operator +(Fraction a, Fraction b)
    {
        var num = a.Num * b.Den + b.Num * a.Den;
        var den = a.Den * b.Den;
        return new Fraction(num, den);
    }

    public Fraction Reduce()
    {
        var gcd = GCD(Math.Abs(Num), Den);
        return new Fraction(Num / gcd, Den / gcd);
    }

    public override string ToString() => $"{Num}/{Den}";

    private long GCD(long a, long b) => a == 0 ? b : GCD(b % a, a);
}