using System.Text.RegularExpressions;

public class Solution
{
    const string pattern = @"(?<sign>[-+]?)(?<numerator>\d+)/(?<denominator>\d+)";

    private static Regex Regex = new(pattern);

    record struct Fraction(int Sign, int Numerator, int Denominator);

    public string FractionAddition(string expression)
    {
        var fractions = Parse(expression).ToList();

        var denominator = 1;
        foreach (var fraction in fractions)
            denominator = LCM(denominator, fraction.Denominator);

        var numerator = 0;        
        foreach (var fraction in fractions)
            numerator += fraction.Sign * denominator /
                fraction.Denominator * fraction.Numerator;
        
        var gcd = GCD(Math.Abs(numerator), Math.Abs(denominator));
        numerator /= gcd;
        denominator /= gcd;

        return $"{numerator}/{denominator}";
    }

    private IEnumerable<Fraction> Parse(string expression)
    {
        foreach (Match match in Regex.Matches(expression))
        {
            var sign = match.Groups["sign"].Value == "-" ? -1 : +1;
            var numerator = int.Parse(match.Groups["numerator"].Value);
            var denominator = int.Parse(match.Groups["denominator"].Value);
            var fraction = new Fraction(sign, numerator, denominator);
            yield return fraction;
        }
    }

    private int GCD(int a, int b) => a == 0 ? b : GCD(b % a, a);

    private int LCM(int a, int b) => a * b / GCD(a, b);
}