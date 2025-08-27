public class Solution
{
    public int[][] SortMatrix(int[][] grid)
    {
        var n = grid.Length;
        var buffer = new List<int>();

        for (var row = 0; row < n; row++)
            SortDiagonal(row, 0, Comparer<int>.Create((a, b) => b - a));

        for (var col = 1; col < n; col++)
            SortDiagonal(0, col, Comparer<int>.Create((a, b) => a - b));

        return grid;

        void SortDiagonal(int row, int col, IComparer<int> comparer)
        {
            buffer.Clear();

            int r = row, c = col;
            while (r < n && c < n)
                buffer.Add(grid[r++][c++]);

            buffer.Sort(comparer);

            r = row; c = col;
            for (var i = 0; i < buffer.Count; i++)
                grid[r++][c++] = buffer[i];
        }
    }
}