public class Solution
{
    public int MaximumDetonation(int[][] bombs)
    {
        var result = 0;
        var n = bombs.Length;

        if (n == 1)
            return 1;

        var stack = new Stack<int>();
        
        var adj = new List<int>[n];

            for (var i = 0; i < n; i++)
                adj[i] = new();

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

        for (var i = 0; i < n; i++)
        {
            Span<bool> visited = stackalloc bool[n];
            visited[i] = true;
            stack.Push(i);
            var count = 0;

            while (stack.TryPop(out var bomb))
            {
                count += 1;

                for (var b = 0; b < adj[bomb].Count; b++)
                {
                    var next = adj[bomb][b];

                    if (!visited[next])
                    {
                        visited[next] = true;
                        stack.Push(next);
                    }
                }
            }

            result = Math.Max(result, count);
            if (result == n)
                break;
        }

        return result;
        
    }
}