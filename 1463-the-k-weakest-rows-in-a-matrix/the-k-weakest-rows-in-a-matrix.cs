public class Solution
{
    public int[] KWeakestRows(int[][] mat, int k) =>
        Enumerable.Range(0, mat.Length)
            .OrderBy(i => mat[i].TakeWhile(s => s == 1).Count())
            .ThenBy(i => i)
            .Take(k)
            .ToArray();
}