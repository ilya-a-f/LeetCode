public class Solution
{
    public IList<IList<int>> AllPathsSourceTarget(int[][] graph)
    {
        var n = graph.Length;
        var path = new List<int>([0]);
        var result = new List<IList<int>>();
        Dfs(0);
        return result;

        void Dfs(int node)
        {
            if (node == n - 1)
            {
                result.Add([..path]);
                return;
            }

            foreach (var next in graph[node])
            {
                path.Add(next);
                Dfs(next);
                path.RemoveAt(path.Count - 1);
            }
        }
    }
}