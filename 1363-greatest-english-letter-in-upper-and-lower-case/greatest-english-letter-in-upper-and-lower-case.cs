public class Solution
{
    public string GreatestLetter(string s)
    {
        var upper = 0;
        var lower = 0;

        foreach (var c in s)
        {
            var letter = 1 << c;
            var _ = char.IsUpper(c) ? upper |= letter : lower |= letter;
        }

        if ((upper & lower) == 0)
            return string.Empty;

        var gr = 30 - int.LeadingZeroCount(upper & lower);
        return ((char)('A' + gr)).ToString();
    }
}