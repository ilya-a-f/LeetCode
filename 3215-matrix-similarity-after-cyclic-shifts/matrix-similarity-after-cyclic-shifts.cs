public class Solution
{
    public bool AreSimilar(int[][] mat, int k) => mat.All(row =>
        row.Concat(row).Skip(k % row.Length).Take(row.Length).SequenceEqual(row));
}