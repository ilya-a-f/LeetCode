public class Solution
{
    public int MinOperations(ReadOnlySpan<char> s)
    {
        var (min, minCount) = (s[0], 1);
        var (max, maxCount) = (s[0], 1);
        var arrIsSorted = true;

        for (var i = 1; i < s.Length; i++)
        {
            if (s[i] < min)
                (min, minCount) = (s[i], 0);

            if (s[i] > max)
                (max, maxCount) = (s[i], 0);

            minCount += min == s[i] ? 1 : 0;
            maxCount += max == s[i] ? 1 : 0;
            arrIsSorted &= s[i - 1] <= s[i];
            max = (char)Math.Max(s[i], max);
            min = (char)Math.Min(s[i], min);
        }

        if (arrIsSorted)
            return 0;

        if (s.Length == 2)
            return -1;

        if (s[0] == min || max == s[^1])
            return 1;

        if (s[0]  != max || maxCount > 1)
            return 2;

        if (s[^1] != min || minCount > 1)
            return 2;

        return 3;
    }
}