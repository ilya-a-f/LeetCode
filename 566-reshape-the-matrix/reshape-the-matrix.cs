public class Solution
{
    public int[][] MatrixReshape(int[][] mat, int r, int c) =>
        r * c != mat.Length * mat[0].Length ? mat :
        mat.SelectMany(row => row).Chunk(c).ToArray();
}