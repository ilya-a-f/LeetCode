public class Solution
{
    public int MaximumDetonation(int[][] bombs)
    {
        var result = 0;
        var n = bombs.Length;
        var visited = new bool[n];
        var stack = new Stack<int>(n);
        var adj = BuildAdjacencyArray();

        for (var i = 0; i < n && result < n; i++)
            result = Math.Max(result, CountBombs(i));

        return result;

        int CountBombs(int first)
        {
            Array.Fill(visited, false);
            visited[first] = true;
            stack.Push(first);
            var count = 1;

            while (stack.TryPop(out var bomb))
            {
                foreach (var next in adj[bomb] ?? [])
                {
                    if (visited[next] == false)
                    {
                        visited[next] = true;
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

            for (var i = 0; i < n - 1; i++)
            for (var j = i + 1; j < n; j++)
            {
                long dx = bombs[i][0] - bombs[j][0];
                long dy = bombs[i][1] - bombs[j][1];
                long distance = dx * dx + dy * dy;
                long ri = bombs[i][2];
                long rj = bombs[j][2];

                if (distance <= ri * ri)
                {
                    adj[i] ??= new();
                    adj[i].Add(j);
                }

                if (distance <= rj * rj)
                {
                    adj[j] ??= new();
                    adj[j].Add(i);
                }
            }

            return adj;
        }
    }
}