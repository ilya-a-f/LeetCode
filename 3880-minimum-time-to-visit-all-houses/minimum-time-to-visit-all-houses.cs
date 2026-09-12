public class Solution
{
    public long MinTotalTime(int[] forward, int[] backward, int[] queries)
    {
        var result = 0L;
        var current = 0;
        var n = forward.Length;
        var prefixF = new long[n + 1];
        var prefixB = new long[n + 1];

        for (var i = 1; i <= n; i++)
        {
            prefixF[i] = forward [i - 1] + prefixF[i - 1];
            prefixB[i] = backward[i - 1] + prefixB[i - 1];
        }

        foreach (var next in queries)
        {
            var timeF = MoveForward (current, next);
            var timeB = MoveBackward(current, next);
            result += Math.Min(timeF, timeB);
            current = next;
        }

        return result;

        long MoveForward(int current, int next)
        {
            if (next > current)
                return prefixF[next] - prefixF[current];

            return prefixF[^1] - prefixF[current] + prefixF[next];
        }

        long MoveBackward(int current, int next)
        {
            if (next < current)
                return prefixB[current + 1] - prefixB[next + 1];

            return prefixB[current + 1] + prefixB[^1] - prefixB[next + 1];
        }
    }
}