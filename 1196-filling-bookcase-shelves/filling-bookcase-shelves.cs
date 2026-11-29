public class Solution
{
    public int MinHeightShelves(int[][] books, int shelfWidth)
    {
        var n = books.Length;
        var dp = new int[n + 1];
        dp.AsSpan(..^1).Fill(int.MaxValue);

        for (var index = n - 1; index >= 0; index--)
        {
            var (width, height) = (0, 0);

            for (var i = index; i < books.Length; i++)
            {
                if ((width += books[i][0]) > shelfWidth)
                    break;

                height = Math.Max(height, books[i][1]);
                dp[index] = Math.Min(dp[index], height + dp[i + 1]);
            }
        }

        return dp[0];
    }
}