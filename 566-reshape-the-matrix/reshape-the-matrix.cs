public class Solution
{
    public int[][] MatrixReshape(int[][] m, int r, int c) =>
        m.Length * m[0].Length == r * c ? m.SelectMany(w => w).Chunk(c).ToArray() : m;
}