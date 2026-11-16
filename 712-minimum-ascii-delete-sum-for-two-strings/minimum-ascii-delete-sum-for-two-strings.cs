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

        return MinimumDeleteSum(i: 0, j: 0);

        int MinimumDeleteSum(int i, int j)
        {
            if (cache[i, j] != int.MaxValue)
                return cache[i, j];

            if (s1[i] == s2[j])
                return cache[i, j] = MinimumDeleteSum(i + 1, j + 1);

            var op1 = s1[i] + MinimumDeleteSum(i + 1, j);
            var op2 = s2[j] + MinimumDeleteSum(i, j + 1);
            return cache[i, j] = Math.Min(op1, op2);
        }
    }
}