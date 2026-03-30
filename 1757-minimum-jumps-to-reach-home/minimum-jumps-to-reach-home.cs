public class Solution
{
    public int MinimumJumps(int[] forbidden, int a, int b, int x)
    {
        var forbiddenSet = forbidden.ToHashSet();
        var max = Math.Max(forbidden.Max(), x) + a + b;

        var queue = new Queue<(int, bool canBack)>();
        var visited = new HashSet<(int, bool canBack)>();

        visited.Add((0, canBack: true));
        queue.Enqueue((0, canBack: true));

        for (var jump = 0; queue.Count > 0; jump++)
        for (var count = queue.Count; count > 0; count--)
        {
            var (pos, canBack) = queue.Dequeue();
            if (pos == x)
                return jump;

            TryNext(pos - b, canBack, isBack: true);
            TryNext(pos + a, canBack, isBack: false);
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