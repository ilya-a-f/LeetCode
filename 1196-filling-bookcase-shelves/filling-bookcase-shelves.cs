public class Solution
{
    public int MinHeightShelves(int[][] books, int shelfWidth)
    {
        var n = books.Length;
        var dp = new int[n];
        Array.Fill(dp, int.MaxValue);
        return MinHeightShelves(0);

        int MinHeightShelves(int index)
        {
            if (index == books.Length)
                return 0;

            var result = dp[index];
            if (result != int.MaxValue)
                return result;

            var (curHeight, curWidth) = (0, 0);

            for (var i = index; i < books.Length; i++)
            {
                if ((curWidth += books[i][0]) > shelfWidth)
                    break;

                var nextHeight = MinHeightShelves(i + 1);
                curHeight = Math.Max(books[i][1], curHeight);
                result = Math.Min(result, curHeight + nextHeight);
            }

            return dp[index] = result;
        }
    }
}