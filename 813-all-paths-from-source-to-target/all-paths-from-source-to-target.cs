public class Solution
{
    public IList<IList<int>> AllPathsSourceTarget(int[][] graph)
    {
        var n = graph.Length;
        var current = new List<int>([0]);
        var result  = new List<IList<int>>();
        Dfs(0);
        return result;

        void Dfs(int node)
        {
            if (node == n - 1)
            {
                result.Add([..current]);
                return;
            }
            
            foreach (var next in graph[node])
            {
                current.Add(next);
                Dfs(next);
                current.RemoveAt(current.Count - 1);
            }
        }
    }
}