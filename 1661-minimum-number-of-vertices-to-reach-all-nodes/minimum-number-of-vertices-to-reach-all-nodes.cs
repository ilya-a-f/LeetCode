public class Solution
{
    public IList<int> FindSmallestSetOfVertices(int n, IList<IList<int>> edges)
    {
        var indegree = new int[n];
        
        foreach (var edge in edges)
        {
            var from = edge[0];
            var to   = edge[1];
            indegree[to] += 1;
        }

        var result = new List<int>();

        for (var i = 0; i < n; i++)
        {
            if (indegree[i] == 0)
                result.Add(i);
        }

        return result;
    }
}