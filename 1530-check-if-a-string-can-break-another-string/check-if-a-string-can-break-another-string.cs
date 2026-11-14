public class Solution
{
    public bool CheckIfCanBreak(string s1, string s2)
    {
        var n = 'z' - 'a' + 1;
        Span<int> freq1 = stackalloc int[n];
        Span<int> freq2 = stackalloc int[n];

        foreach (var c1 in s1)
            freq1[c1 - 'a']++;

        foreach (var c2 in s2)
            freq2[c2 - 'a']++;

        var allGE = true;
        var allLE = true;

        for (int i1 = 0, i2 = 0; i1 < n && (allGE || allLE);)
        {
            if (freq1[i1] == 0)
            {
                i1 += 1;
                continue;
            }
            
            if (freq2[i2] == 0)
            {
                i2 += 1;
                continue;
            }

            var c = Math.Min(freq1[i1], freq2[i2]);

            allGE &= i1 >= i2;
            allLE &= i1 <= i2;

            freq1[i1] -= c;
            freq2[i2] -= c;
        }

        return allGE || allLE;
    }
}