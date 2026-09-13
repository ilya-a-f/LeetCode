public class Solution
{
    const int StartHouse = 0;

    public long MinTotalTime(int[] forward, int[] backward, int[] queries)
    {
        var result = 0L;
        var curr = StartHouse;
        var n = forward.Length;
        Span<long> prefixF = stackalloc long[n + 1];
        Span<long> prefixB = stackalloc long[n + 1];

        for (var i = 1; i <= n; i++)
        {
            prefixF[i] = prefixF[i - 1] + forward[i - 1];
            prefixB[i] = prefixB[i - 1] + backward[i % n];
        }

        foreach (var next in queries)
        {
            var timeF = prefixF[next] - prefixF[curr];
            var timeB = prefixB[curr] - prefixB[next];

            timeF = (timeF + prefixF[^1]) % prefixF[^1];
            timeB = (timeB + prefixB[^1]) % prefixB[^1];

            result += Math.Min(timeF, timeB);
            curr = next;
        }

        return result;
    }
}