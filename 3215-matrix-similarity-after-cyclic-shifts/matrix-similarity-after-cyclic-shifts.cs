public class Solution
{
    public bool AreSimilar(int[][] mat, int k) =>
        mat.All(row => RowSimilar(row, k, row.Length));

    public bool RowSimilar(int[] row, int k, int n) =>
        Enumerable.Range(0, n).All(i => row[i] == row[(i + k) % n]);
}