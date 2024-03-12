public class Solution
{
    public int[][] MatrixReshape(int[][] mat, int r, int c) =>
        mat.Length * mat[0].Length == r * c ? mat.SelectMany(r => r).Chunk(c).ToArray() : mat;
}