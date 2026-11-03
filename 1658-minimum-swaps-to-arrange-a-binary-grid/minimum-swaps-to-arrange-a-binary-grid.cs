public class Solution
{
    public int MinSwaps(int[][] grid)
    {
        var result = 0;
        var n = grid.Length;

        for (var i = 0; i < n; i++)
        {
            if (TryFindRow(i, out var j))
                result += MoveRowUp(i, j);
            else
                return -1;
        }

        return result;

        bool TryFindRow(int i, out int j)
        {
            for (j = i; j < n; j++)
            {
                if (grid[j].LastIndexOf(1) <= i)
                    return true;
            }

            return false;
        }

        int MoveRowUp(int to, int from)
        {
            var moves = 0;

            for (var i = from; i != to; i--)
                (grid[i], grid[i - 1]) = (grid[i - 1], grid[i]);

            return from - to;
        }
    }
}