public class Solution
{
    const bool Red = false;
    const bool Blue = true;

    public int[] ShortestAlternatingPaths(int n, int[][] redEdges, int[][] blueEdges)
    {
        var redAdj = BuildAdjacencyArray(redEdges);
        var blueAdj = BuildAdjacencyArray(blueEdges);
        var blueVisited = new bool[n];
        var redVisited = new bool[n];
        var answer = new int[n];
        Array.Fill(answer, -1);

        var queue = new Queue<(int Node, bool ByColor)>();
        queue.Enqueue((0, Blue));
        queue.Enqueue((0, Red));
        blueVisited[0] = true;
        redVisited[0] = true;

        for (var length = 0; queue.Count > 0; length++)
        for (var count = queue.Count; count > 0; count--)
        {
            var (x, byColor) = queue.Dequeue();
            if (answer[x] == -1)
                answer[x] = length;

            var visited = byColor ? redVisited : blueVisited;
            var adj = byColor ? redAdj : blueAdj;

            foreach (var next in adj[x])
            {
                if (visited[next] == false)
                {
                    visited[next] = true;
                    queue.Enqueue((next, !byColor));
                }
            }
        }

        return answer;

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