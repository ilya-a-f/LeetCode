public class Solution
{
    public bool AreSimilar(int[][] mat, int k) =>
        mat.All(row => RowSimilar(row, k));

    public bool RowSimilar(int[] row, int k) =>
        Enumerable.Range(0, row.Length).All(i => row[i] == row[(i + k) % row.Length]);
        //row.Concat(row).Skip(k % row.Length).Take(row.Length).SequenceEqual(row);
}