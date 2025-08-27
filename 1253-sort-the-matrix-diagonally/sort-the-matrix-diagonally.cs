public class Solution
{
    public int[][] DiagonalSort(int[][] mat)
    {
        var m = mat.Length;
        var n = mat[0].Length;
        var buffer = new List<int>();

        for (var d = 0; d < m + n - 1; d++)
            SortDiagonal(d);

        return mat;

        void SortDiagonal(int d)
        {
            buffer.Clear();
            var r = Math.Max(0, m - d - 1);
            var c = Math.Max(0, d - m + 1);

            for (; r < m && c < n; r++, c++)
                buffer.Add(mat[r][c]);
            
            buffer.Sort();
            r = Math.Max(0, m - d - 1);
            c = Math.Max(0, d - m + 1);

            for (var i = 0; i < buffer.Count; i++)
                mat[r++][c++] = buffer[i];
        }
    }
}