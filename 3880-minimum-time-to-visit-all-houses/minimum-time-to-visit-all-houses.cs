public class Solution
{
    public long MinTotalTime(int[] forward, int[] backward, int[] queries)
    {
        var curr = 0;
        var result = 0L;
        var n = forward.Length;
        var prefixF = new long[n + 1];
        var prefixB = new long[n + 1];

        for (var i = 1; i <= n; i++)
        {
            prefixF[i] = prefixF[i - 1] + forward[i - 1];
            prefixB[i] = prefixB[i - 1] + backward[i - 1];
        }

        foreach (var next in queries)
        {
            var timeF = prefixF[next] - prefixF[curr];
            var timeB = prefixB[curr + 1] - prefixB[next + 1];

            if (next < curr)
                timeF += prefixF[^1];
            else
                timeB += prefixB[^1];

            result += Math.Min(timeF, timeB);
            curr = next;
        }

        return result;
    }
}