public class Solution
{
    public int MinimumDeleteSum(string s1, string s2)
    {
        var cache = new Dictionary<(int, int), int>();
        return MinimumDeleteSum(i: 0, j: 0);

        int MinimumDeleteSum(int i, int j)
        {
            if (i == s1.Length && j == s2.Length)
                return 0;

            var key = (i, j);
            if (cache.TryGetValue(key, out var result))
                return result;

            if (i == s1.Length || j == s2.Length)
            {
                var rest = 0;

                while (i < s1.Length)
                    rest += s1[i++];

                while (j < s2.Length)
                    rest += s2[j++];

                return cache[key] = rest;
            }

            if (s1[i] == s2[j])
                return cache[key] = MinimumDeleteSum(i + 1, j + 1);

            var op1 = s1[i] + MinimumDeleteSum(i + 1, j);
            var op2 = s2[j] + MinimumDeleteSum(i, j + 1);
            return cache[key] = Math.Min(op1, op2);
        }
    }
}