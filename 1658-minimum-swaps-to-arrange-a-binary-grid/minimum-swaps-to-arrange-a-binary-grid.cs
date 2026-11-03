public class Solution
{
    public int MinSwaps(int[][] grid)
    {
        var result = 0;
        var n = grid.Length;
        Span<int> last = stackalloc int[n];
        
        for (var r = 0; r < n; r++)
            last[r] = grid[r].LastIndexOf(1);

        for (var i = 0; i < n; i++)
        {
            if (FindSatisfyingRow(last, to: i, out var j))
                result += SwapRowUp(last, to: i, from: j);
            else
                return -1;
        }

        return result;

        bool FindSatisfyingRow(Span<int> last, int to, out int from)
        {
            for (from = to; from < n; from++)
            {
                if (last[from] <= to)
                    return true;
            }

            return false;
        }

        int SwapRowUp(Span<int> last, int to, int from)
        {
            for (var r = from; r != to; r--)
            {
                Swap(ref grid[r], ref grid[r - 1]);
                Swap(ref last[r], ref last[r - 1]);
            }

            return from - to;
        }

        void Swap<T>(ref T a, ref T b) => (a, b) = (b, a);
    }
}