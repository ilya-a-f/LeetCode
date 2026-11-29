public class Solution
{
    public int MinHeightShelves(int[][] books, int shelfWidth)
    {
        var n = books.Length;
        var dp = new int[n + 1];
        Array.Fill(dp, int.MaxValue);
        dp[n] = 0;

        for (var index = n - 1; index >= 0; index--)
        {
            var result = int.MaxValue;
            var (curHeight, curWidth) = (0, 0);

            for (var i = index; i < books.Length; i++)
            {
                if ((curWidth += books[i][0]) > shelfWidth)
                    break;

                var nextHeight = dp[i + 1];
                curHeight = Math.Max(books[i][1], curHeight);
                result = Math.Min(result, curHeight + nextHeight);
            }

            dp[index] = result;
        }

        return dp[0];
    }
}