public class Solution
{
    public int LongestPalindromeSubseq(string s)
    {
        var cache = new Dictionary<(int, int), int>();
        return Search(0, s.Length - 1);

        int Search(int i, int j)
        {
            if (i == j)
                return 1;

            if (i > j)
                return 0;

            var key = (i, j);
            if (cache.TryGetValue(key, out var result))
                return result;

            if (s[i] == s[j])
                return cache[key] = Search(i + 1, j - 1) + 2;

            var op1 = Search(i + 1, j);
            var op2 = Search(i, j - 1);
            return cache[key] = Math.Max(op1, op2);
        }
    }
}