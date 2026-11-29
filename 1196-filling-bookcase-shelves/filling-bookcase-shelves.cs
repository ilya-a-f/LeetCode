public class Solution
{
    public int MinHeightShelves(int[][] books, int shelfWidth)
    {
        var cache = new Dictionary<int, int>();
        return MinHeightShelves(0);

        int MinHeightShelves(int index)
        {
            if (index == books.Length)
                return 0;

            if (!cache.TryGetValue(index, out var result))
                result = int.MaxValue;
            else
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

            return cache[index] = result;
        }
    }
}