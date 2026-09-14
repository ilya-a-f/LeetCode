public class Solution
{
    public int[][] CyclicShift(int n, int[][] grid, int[] rowShift, int[] colShift)
    {
        for (var i = 0; i < n; i++)
            MakeRowShift(i, rowShift[i]);

        Transpose();

        for (var j = 0; j < n; j++)
            MakeRowShift(j, colShift[j]);

        Transpose();

        return grid;

        void MakeRowShift(int row, int shift)
        {
            var span = grid[row].AsSpan();
            span[..shift].Reverse();
            span[shift..].Reverse();
            span.Reverse();
        }

        void Transpose()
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