public class Solution
{
    const bool Red = false;
    const bool Blue = true;

    public int[] ShortestAlternatingPaths(int n, int[][] redEdges, int[][] blueEdges)
    {
        var answer = new int[n];
        var redVisited = new bool[n];
        var blueVisited = new bool[n];
        var redAdj = BuildAdjacencyArray(redEdges);
        var blueAdj = BuildAdjacencyArray(blueEdges);
        var queue = new Queue<(int Node, bool Color)>();

        TryEnqueue(0, Red);
        TryEnqueue(0, Blue);
        Array.Fill(answer, -1);

        for (var length = 0; queue.Count > 0; length++)
        for (var count = queue.Count; count > 0; count--)
        {
            var (x, color) = queue.Dequeue();
            if (answer[x] == -1)
                answer[x] = length;

            foreach (var next in GetAdj(color)[x])
                TryEnqueue(next, color);
        }

        return answer;

        List<int>[] GetAdj(bool color) => color ? redAdj : blueAdj;

        void TryEnqueue(int node, bool color)
        {
            var visited = color ? redVisited : blueVisited;

            if (!visited[node])
            {
                visited[node] = true;
                queue.Enqueue((node, !color));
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