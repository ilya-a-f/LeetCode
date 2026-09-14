public class Solution
{
    public int[][] CyclicShift(int n, int[][] grid, int[] rowShift, int[] colShift)
    {
        RotateRows(rowShift);
        TransposeMatrix();
        RotateRows(colShift);
        TransposeMatrix();
        return grid;

        void RotateRows(int[] shifts)
        {
            for (var i = 0; i < n; i++)
            {
                var p = shifts[i] % n;
                Array.Reverse(grid[i], 0, p);
                Array.Reverse(grid[i], p, n - p);
                Array.Reverse(grid[i], 0, n);
            }
        }

        void TransposeMatrix()
        {
            for (var i = 0; i < n - 1; i++)
            for (var j = i + 1; j < n; j++)
            {
                ref var a = ref grid[i][j];
                ref var b = ref grid[j][i];
                (a, b) = (b, a);
            }
        }
    }
}