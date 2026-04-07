public class Solution
{
    public int MaximumDetonation(int[][] bombs)
    {
        var result = 0;
        var n = bombs.Length;
        var adj = BuildAdjacencyArray();

        for (var i = 0; i < n; i++)
            result = Math.Max(result, CountBombs(i));

        return result;

        int CountBombs(int first)
        {
            var count = 0;
            var stack = new Stack<int>();
            var visited = new bool[n];
            visited[first] = true;
            stack.Push(first);

            while (stack.TryPop(out var bomb))
            {
                count += 1;

                foreach (var next in adj[bomb])
                {
                    if (!visited[next])
                    {
                        visited[next] = true;
                        stack.Push(next);
                    }
                }
            }

            return count;
        }

        List<int>[] BuildAdjacencyArray()
        {
            var adj = new List<int>[n];
            
            for (var i = 0; i < n; i++)
            for (var j = 0; j < n; j++)
            {
                adj[i] ??= new();
                var dx = bombs[i][0] - bombs[j][0];
                var dy = bombs[i][1] - bombs[j][1];
                var rr = bombs[i][2];

                if (1L * dx * dx + 1L * dy * dy <= 1L * rr * rr)
                    adj[i].Add(j);
            }

            return adj;
        }
        
    }
}