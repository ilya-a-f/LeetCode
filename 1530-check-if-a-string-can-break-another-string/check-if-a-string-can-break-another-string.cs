public class Solution
{
    public bool CheckIfCanBreak(string s1, string s2)
    {
        Span<int> freq1 = stackalloc int['z' - 'a' + 1];
        Span<int> freq2 = stackalloc int['z' - 'a' + 1];

        foreach (var c in s1)
            freq1[c - 'a']++;

        foreach (var c in s2)
            freq2[c - 'a']++;

        var allGE = true;
        var allLE = true;
        var (i1, i2) = (0, 0);

        while (i1 < freq1.Length && i2 < freq2.Length)
        {
            while (i1 < freq1.Length && freq1[i1] == 0)
                i1++;

            while (i2 < freq2.Length && freq2[i2] == 0)
                i2++;

            if (i1 == freq1.Length || i2 == freq2.Length)
                break;

            allGE &= i1 >= i2;
            allLE &= i1 <= i2;

            var c1 = freq1[i1];
            var c2 = freq2[i2];
            var c = Math.Min(c1, c2);
            freq1[i1] -= c;
            freq2[i2] -= c;
        }

        return allGE || allLE;
    }
}