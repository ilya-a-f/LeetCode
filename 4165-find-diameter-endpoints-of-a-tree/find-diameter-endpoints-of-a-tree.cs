public class Solution
{
    public string FindSpecialNodes(int n, int[][] edges)
    {
        var adj = BuildAdjacencyList();
        var buffer = new int[n];

        var ends = Bfs(0);
        foreach (var end in ends)
            buffer[end] = 1;

        foreach (var end in Bfs(ends[0]))
            buffer[end] = 1;

        return string.Concat(buffer);

        List<int> Bfs(int start)
        {
            var visited = new bool[n];
            visited[start] = true;
            
            var nextLevel = new List<int>() { start };
            var prevLevel = new List<int>();

            while (nextLevel.Count > 0)
            {
                (prevLevel, nextLevel) = (nextLevel, new());

                foreach (var node in prevLevel)
                foreach (var next in adj[node])
                {
                    if (!visited[next])
                    {
                        nextLevel.Add(next);
                        visited[next] = true;
                    }
                }
            }

            return prevLevel;
        }

        List<int>[] BuildAdjacencyList()
        {
            var adj = new List<int>[n];

            for (var i = 0; i < n; i++)
                adj[i] = new();

            foreach (var edge in edges)
            {
                var a = edge[0];
                var b = edge[1];
                adj[a].Add(b);
                adj[b].Add(a);
            }

            return adj;
        }
    }
}