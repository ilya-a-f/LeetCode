public class Solution
{
    public int MinHeightShelves(int[][] books, int shelfWidth)
    {
        Span<int> dp = stackalloc int[books.Length + 1];

        for (var i = books.Length - 1; i >= 0; i--)
        {
            var width = 0;
            var maxHeight = 0;
            dp[i] = int.MaxValue;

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