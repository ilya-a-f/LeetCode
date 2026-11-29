public class Solution
{
    public int MinHeightShelves(int[][] books, int shelfWidth)
    {
        var n = books.Length;
        var dp = new int[n + 1];
        dp.AsSpan(..^1).Fill(int.MaxValue);

        for (var index = n - 1; index >= 0; index--)
        {
            var curWidth = 0;
            var curHeight = 0;

            for (var i = index; i < books.Length; i++)
            {
                if ((curWidth += books[i][0]) > shelfWidth)
                    break;

                curHeight = Math.Max(books[i][1], curHeight);
                dp[index] = Math.Min(dp[index], curHeight + dp[i + 1]);
            }
        }

        return dp[0];
    }
}