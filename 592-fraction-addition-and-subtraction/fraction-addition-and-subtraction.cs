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

    const string Pattern = @"(?<numerator>[-+]?\d+)/(?<denominator>\d+)";

    private static Regex Regex = new(Pattern);

    private static IEnumerable<Fraction> Parse(string expression)
    {
        foreach (Match match in Regex.Matches(expression))
        {
            var numerator = int.Parse(match.Groups["numerator"].Value);
            var denominator = int.Parse(match.Groups["denominator"].Value);
            yield return new Fraction(numerator, denominator);
        }
    }
}

record struct Fraction(int Num, int Den)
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

    private int GCD(int a, int b) => a == 0 ? b : GCD(b % a, a);
}