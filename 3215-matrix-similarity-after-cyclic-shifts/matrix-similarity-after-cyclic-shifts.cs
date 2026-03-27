public class Solution
{
    public bool AreSimilar(int[][] mat, int k) =>
        mat.All(row => RowSimilar(row, k));

    public bool RowSimilar(int[] row, int k) =>
        row.Select((_, i) => row[(i + k) % row.Length]).SequenceEqual(row);
}