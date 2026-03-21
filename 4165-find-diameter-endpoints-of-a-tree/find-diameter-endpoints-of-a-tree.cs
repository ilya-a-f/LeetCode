public class Solution
{
    public string FindSpecialNodes(int n, int[][] edges)
    {
        var adj = BuildAdjacencyList();
        var nodes1 = FindFarestNodes(0);
        var nodes2 = FindFarestNodes(nodes1[0]);

        var buffer = new char[n];
        Array.Fill(buffer, '0');

        foreach (var node in nodes1)
            buffer[node] = '1';

        foreach (var node in nodes2)
            buffer[node] = '1';

        return new string(buffer);

        List<int> FindFarestNodes(int start)
        {
            var nextLevel = new List<int>();
            var prevLevel = new List<int>();
            var visited = new bool[n];
            visited[start] = true;
            nextLevel.Add(start);

            while (nextLevel.Count > 0)
            {
                (prevLevel, nextLevel) = (nextLevel, prevLevel);
                nextLevel.Clear();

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