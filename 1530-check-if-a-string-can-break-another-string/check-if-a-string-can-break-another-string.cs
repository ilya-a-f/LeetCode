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

        var gtOrEq = true;
        var ltOrEq = true;

        for (int i1 = 0, i2 = 0; i1 < n && (gtOrEq || ltOrEq);)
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

            var min = Math.Min(freq1[i1], freq2[i2]);

            freq1[i1] -= min;
            freq2[i2] -= min;

            gtOrEq &= i1 >= i2;
            ltOrEq &= i1 <= i2;
        }

        return gtOrEq || ltOrEq;
    }
}