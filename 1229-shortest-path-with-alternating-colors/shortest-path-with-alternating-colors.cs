public class Solution
{
    const bool Red = false;
    const bool Blue = true;

    public int[] ShortestAlternatingPaths(int n, int[][] redEdges, int[][] blueEdges)
    {
        var answer = new int[n];
        var redVisited = new BitArray(n);
        var blueVisited = new BitArray(n);
        var redAdj = BuildAdjacencyArray(redEdges);
        var blueAdj = BuildAdjacencyArray(blueEdges);
        var queue = new Queue<(int Node, bool ViaColor)>();

        TryEnqueue(0, Red);
        TryEnqueue(0, Blue);
        Array.Fill(answer, -1);

        for (var length = 0; queue.Count > 0; length++)
        for (var count = queue.Count; count > 0; count--)
        {
            var (x, viaColor) = queue.Dequeue();
            if (answer[x] == -1)
                answer[x] = length;

            var adj = viaColor ? redAdj : blueAdj;

            foreach (var next in adj[x])
                TryEnqueue(next, viaColor);
        }

        return answer;

        void TryEnqueue(int node, bool viaColor)
        {
            BitArray visited = viaColor ? redVisited : blueVisited;

            if (!visited[node])
            {
                visited[node] = true;
                queue.Enqueue((node, !viaColor));
            }
        }

        List<int>[] BuildAdjacencyArray(int[][] edges)
        {
            var adj = new List<int>[n];

            for (var i = 0; i < n; i++)
                adj[i] = new();

            foreach (var edge in edges)
                adj[edge[0]].Add(edge[1]);

            return adj;
        }
    }
}