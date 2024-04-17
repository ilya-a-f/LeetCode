public class Solution
{
    public bool IsSumEqual(string firstWord, string secondWord, string targetWord)
    {
        var f = NumericalValue(firstWord);
        var s = NumericalValue(secondWord);
        var t = NumericalValue(targetWord);
        // Console.WriteLine($"f={f} s={s} t={t}");
        return f + s == t;
    }

    int NumericalValue(string s) => int.Parse(string.Concat(s.Select(c => c - 'a')));
}