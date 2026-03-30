public class Solution
{
    public int MinimumJumps(int[] forbidden, int a, int b, int x)
    {
        var forbiddenSet = forbidden.ToHashSet();
        var max = Math.Max(forbidden.Max(), x) + a + b;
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

            TryNext(pos + a, canBack, isBack: false);
            TryNext(pos - b, canBack, isBack: true);
        }

        return -1;

        void TryNext(int pos, bool canBack, bool isBack)
        {
            if (pos < 0 || pos > max)
                return;

            if (!canBack && isBack)
                return;

            if (forbiddenSet.Contains(pos))
                return;

            if (visited.Add((pos, !isBack)))
                queue.Enqueue((pos, !isBack));
        }
    }
}