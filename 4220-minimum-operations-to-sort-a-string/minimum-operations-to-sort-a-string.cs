public class Solution
{
    public int MinOperations(ReadOnlySpan<char> s)
    {
        var min = s[0];
        var max = s[0];
        var pre = '\0';
        var isSorted = true;

        foreach (var c in s)
        {
            isSorted &= pre <= (pre = c);
            max = (char)Math.Max(c, max);
            min = (char)Math.Min(c, min);
        }

        if (isSorted)
            return 0;

        if (s.Length == 2)
            return -1;        

        var minCount = s.Count(min);
        var maxCount = s.Count(max);

        if (s[0] == min || max == s[^1])
            return 1;

        if (s[0] == max && maxCount == 1 &&
            s[^1] == min && minCount == 1)
            return 3;

        return 2;

        static bool IsSorted(ReadOnlySpan<char> s)
        {
            for (var i = 1; i < s.Length; i++)
            {
                if (s[i] < s[i - 1])
                    return false;
            }

            return true;
        }
    }
}