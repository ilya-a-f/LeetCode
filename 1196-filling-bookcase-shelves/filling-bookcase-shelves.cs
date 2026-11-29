public class Solution
{
    public int MinHeightShelves(int[][] books, int shelfWidth)
    {
        var n = books.Length;
        var dp = new int[n + 1];
        dp.AsSpan(..^1).Fill(int.MaxValue);

        for (var i = n - 1; i >= 0; i--)
        {
            var (width, maxHeight) = (0, 0);

            for (var j = i; j < books.Length; j++)
            {
                if ((width += books[j][0]) > shelfWidth)
                    break;

                maxHeight = Math.Max(maxHeight, books[j][1]);
                dp[i] = Math.Min(dp[i], maxHeight + dp[j + 1]);
            }
        }

        return dp[0];
    }
}