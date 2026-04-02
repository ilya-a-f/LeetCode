public class Solution
{
    public int[] MaxTargetNodes(int[][] edges1, int[][] edges2, int k)
    {
        var dist1 = FindTargetNodes(edges1, k);
        var dist2 = FindTargetNodes(edges2, k - 1);
        var max = dist2.Max();
        return Array.ConvertAll(dist1, d => d + max);

        int[] FindTargetNodes(int[][] edges, int dist)
        {
            var nodes = edges.Length + 1;
            var distances = new int[nodes];
            var adj = BuildAdjacencyList(edges);
            
            for (var i = 0; i < nodes; i++)
                distances[i] = FindTargetCount(i, dist, adj);
            
            return distances;
        }

        int FindTargetCount(int start, int dist, List<int>[] adj)
        {
            var result = 0;
            var nodes = adj.Length;
            var visited = new bool[nodes];
            var queue = new Queue<int>();
            visited[start] = true;
            queue.Enqueue(start);

            for (var step = 0; step <= dist; step++)
            {
                result += queue.Count;

                for (var count = queue.Count; count > 0; count--)
                {
                    var node = queue.Dequeue();

                    foreach (var next in adj[node])
                    {
                        if (!visited[next])
                        {
                            visited[next] = true;
                            queue.Enqueue(next);
                        }
                    }
                }
            }

            return result;
        }

        List<int>[] BuildAdjacencyList(int[][] edges)
        {
            var nodes = edges.Length + 1;
            var list = new List<int>[nodes];

            for (var i = 0; i < nodes; i++)
                list[i] = new();
            
            foreach (var edge in edges)
            {
                var a = edge[0];
                var b = edge[1];
                list[a].Add(b);
                list[b].Add(a);
            }

            return list;
        }
    }
}