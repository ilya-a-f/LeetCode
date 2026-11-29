public class Solution
{
    public int MinHeightShelves(int[][] books, int shelfWidth)
    {
        var n = books.Length;
        var dp = new int[n + 1];

        for (var i = n - 1; i >= 0; i--)
        {
            var width = 0;
            var maxHeight = 0;
            dp[i] = int.MaxValue;

            for (var j = i; j < n; j++)
            {
                if ((width += books[j][0]) <= shelfWidth)
                {
                    maxHeight = Math.Max(maxHeight, books[j][1]);
                    dp[i] = Math.Min(dp[i], maxHeight + dp[j + 1]);
                }
            }
        }

        return dp[0];
    }
}