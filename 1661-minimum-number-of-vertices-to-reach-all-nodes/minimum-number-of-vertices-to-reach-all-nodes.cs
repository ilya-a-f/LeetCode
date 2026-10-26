public class Solution
{
    public IList<int> FindSmallestSetOfVertices(int n, IList<IList<int>> edges) =>
        Enumerable.Range(0, n).Except(edges.Select(e => e[1])).ToList();
}