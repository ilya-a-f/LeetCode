public class Solution
{
    public int LongestPalindromeSubseq(string s)
    {
        var n = s.Length;
        var cache = new int[n, n];

        for (var i = 0; i < n; i++)
        for (var j = 0; j < n; j++)
            cache[i, j] = int.MinValue;

        return Search(0, s.Length - 1);

        int Search(int i, int j)
        {
            if (i == j)
                return 1;

            if (i > j)
                return 0;

            if (cache[i, j] != int.MinValue)
                return cache[i, j];

            if (s[i] == s[j])
                return cache[i, j] = Search(i + 1, j - 1) + 2;

            var op1 = Search(i + 1, j);
            var op2 = Search(i, j - 1);
            return cache[i, j] = Math.Max(op1, op2);
        }
    }
}