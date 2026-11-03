public class Solution
{
    public int MinSwaps(int[][] grid)
    {
        var result = 0;
        var n = grid.Length;
        var last = new int[n];

        for (var r = 0; r < n; r++)
            last[r] = grid[r].LastIndexOf(1);

        for (var to = 0; to < n; to++)
        {
            if (TryFindValidRow(to, out var from))
                result += SwapRowUp(to, from);
            else
                return -1;
        }

        return result;

        bool TryFindValidRow(int to, out int from)
        {
            for (from = to; from < n; from++)
            {
                if (last[from] <= to)
                    return true;
            }

            return false;
        }

        int SwapRowUp(int to, int from)
        {
            for (var r = from; r > to; r--)
            {
                (grid[r], grid[r - 1]) = (grid[r - 1], grid[r]);
                (last[r], last[r - 1]) = (last[r - 1], last[r]);
            }

            return from - to;
        }
    }
}