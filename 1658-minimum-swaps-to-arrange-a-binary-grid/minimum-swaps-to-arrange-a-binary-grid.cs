public class Solution
{
    public int MinSwaps(int[][] grid)
    {
        var result = 0;
        var n = grid.Length;
        var last = new int[n];

        for (var r = 0; r < n; r++)
            last[r] = grid[r].LastIndexOf(1);

        for (var i = 0; i < n; i++)
        {
            if (FindSatisfyingRow(to: i, out var j))
                result += SwapRowUp(to: i, from: j);
            else
                return -1;
        }

        return result;

        bool FindSatisfyingRow(int to, out int from)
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
            for (var r = from; r != to; r--)
            {
                (grid[r], grid[r - 1]) = (grid[r - 1], grid[r]);
                (last[r], last[r - 1]) = (last[r - 1], last[r]);
            }

            return from - to;
        }
    }
}