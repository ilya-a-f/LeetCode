public class Solution
{
    public int MinimumDeleteSum(string s1, string s2)
    {
        var cache = new int[s1.Length + 1, s2.Length + 1];

        for (var i = 0; i <= s1.Length; i++)
        for (var j = 0; j <= s2.Length; j++)
            cache[i, j] = int.MaxValue;

        cache[s1.Length, s2.Length] = 0;

        for (var i = s1.Length - 1; i >= 0; i--)
            cache[i, s2.Length] = cache[i + 1, s2.Length] + s1[i];

        for (var j = s2.Length - 1; j >= 0; j--)
            cache[s1.Length, j] = cache[s1.Length, j + 1] + s2[j];

        for (var i = s1.Length - 1; i >= 0; i--)
        for (var j = s2.Length - 1; j >= 0; j--)
        {
            if (s1[i] == s2[j])
            {
                cache[i, j] = cache[i + 1, j + 1];
                continue;
            }

            var op1 = s1[i] + cache[i + 1, j];
            var op2 = s2[j] + cache[i, j + 1];
            cache[i, j] = Math.Min(op1, op2);
        }

        return cache[0, 0];
    }
}