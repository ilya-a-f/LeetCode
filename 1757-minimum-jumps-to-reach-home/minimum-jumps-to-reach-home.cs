public class Solution
{
    public int MinimumJumps(int[] forbidden, int a, int b, int x)
    {
        var forbiddenSet = forbidden.ToHashSet();
        var max = Math.Max(forbidden.Max(), x) + 2 * Math.Max(a, b);
        var visited = new HashSet<(int pos, bool canBack)>();
        var queue = new Queue<(int pos, bool canBack)>();
        queue.Enqueue((0, true));
        visited.Add((0, true));

        for (var jump = 0; queue.Count > 0; jump++)                        
        for (var count = queue.Count; count > 0; count--)
        {
            var (pos, canBack) = queue.Dequeue();
            if (pos == x)
                return jump;
            
            if (pos > max)
                continue;

            if (!forbiddenSet.Contains(pos + a)
                && visited.Add((pos + a, true)))
                queue.Enqueue((pos + a, true));

            if (canBack && pos - b >= 0
                && !forbiddenSet.Contains(pos - b)
                && visited.Add((pos - b, false)))
                queue.Enqueue((pos - b, false));
        }

        return -1;
    }
}