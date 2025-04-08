public class Solution
{
    public int CountComponents(int n, int[][] edges)
    {
        var result = 0;
        var dict = BuildDict();
        var visited = new bool[n];

        for (var i = 0; i < n; i++)
        {
            if (!visited[i])
            {
                result += 1;
                Dfs(i);
            }
        }

        return result;

        void Dfs(int node)
        {
            visited[node] = true;

            foreach (var next in dict[node])
            {
                if (!visited[next])
                    Dfs(next);
            }
        }

        Dictionary<int, List<int>> BuildDict()
        {
            var dict = new Dictionary<int, List<int>>();

            for (var i = 0; i < n; i++)
            {
                dict[i] = new();
            }

            foreach (var edge in edges)
            {
                dict[edge[0]].Add(edge[1]);
                dict[edge[1]].Add(edge[0]);
            }

            return dict;        
        }
    }
}