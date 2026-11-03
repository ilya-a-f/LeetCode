public class Solution
{
    public int MinSwaps(int[][] grid)
    {
        var result = 0;
        var n = grid.Length;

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
                if (grid[from].LastIndexOf(1) <= to)
                    return true;
            }

            return false;
        }

        int SwapRowUp(int to, int from)
        {
            for (var i = from; i != to; i--)
            {
                var tmp = grid[i - 1];
                grid[i - 1] = grid[i];
                grid[i] = tmp;
            }

            return from - to;
        }
    }
}