public class Solution
{
    public int FindChampion(int n, int[][] edges) =>
        Enumerable.Range(0, n).Except(edges.Select(e => e[1])).ToList() is [var a] ? a : -1;
}