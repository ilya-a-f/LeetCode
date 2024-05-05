public class Solution
{
    public int[][] Construct2DArray(int[] original, int m, int n) =>
        m * n != original.Length ? [] : original.Chunk(n).ToArray();
}