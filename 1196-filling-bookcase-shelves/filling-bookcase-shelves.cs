public class Solution
{
    public int MinHeightShelves(int[][] books, int shelfWidth)
    {
        var n = books.Length;
        var cache = new Dictionary<int, int>();
        return MinHeightShelves(0);

        int MinHeightShelves(int index)
        {
            if (index == n)
                return 0;
            
            if (cache.TryGetValue(index, out var result))
                return result;

            var minHeight = int.MaxValue;
            var curHeight = 0;
            var curWidth = 0;

            for (var i = index; i < n; i++)
            {
                var thickness = books[i][0];
                var height    = books[i][1];

                if (curWidth + thickness > shelfWidth)
                    break;

                curHeight = Math.Max(height, curHeight);
                curWidth += thickness;

                var needHeight = MinHeightShelves(i + 1);
                minHeight = Math.Min(minHeight, needHeight + curHeight);
            }

            return cache[index] = minHeight;
        }
    }
}