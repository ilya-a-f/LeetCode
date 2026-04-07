public class Solution
{
    public int MaximumDetonation(int[][] bombs)
    {
        var result = 0;
        var n = bombs.Length;
        var visited = new int[n];  // generation index replaces bool[] to avoid Array.Fill
        var generation = 0;        // bump once per DFS call instead of clearing the array
        var stack = new Stack<int>(n);
        var adj = BuildAdjacencyArray();

        for (var i = 0; i < n && result < n; i++)
            result = Math.Max(result, CountBombs(i));

        return result;

        int CountBombs(int first)
        {
            generation++;                  // O(1) reset: "unvisited" now means visited[x] != generation
            visited[first] = generation;
            stack.Push(first);
            var count = 1;

            while (stack.TryPop(out var bomb))
            {
                foreach (var next in adj[bomb])   // no null-coalescing needed; lists are pre-initialized
                {
                    if (visited[next] != generation)
                    {
                        visited[next] = generation;
                        stack.Push(next);
                        count += 1;
                    }
                }
            }

            return count;
        }

        List<int>[] BuildAdjacencyArray()
        {
            var adj = new List<int>[n];
            for (var i = 0; i < n; i++) adj[i] = new();  // pre-initialize all lists; removes ??= and ?? [] in hot paths

            for (var i = 0; i < n - 1; i++)
            for (var j = i + 1; j < n; j++)
            {
                long dx = bombs[i][0] - bombs[j][0];
                long dy = bombs[i][1] - bombs[j][1];
                long distance = dx * dx + dy * dy;
                long ri = bombs[i][2];
                long rj = bombs[j][2];

                if (distance <= ri * ri)
                    adj[i].Add(j);

                if (distance <= rj * rj)
                    adj[j].Add(i);
            }

            return adj;
        }
    }
}