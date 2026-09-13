public class Solution
{
    public long MinTotalTime(int[] forward, int[] backward, int[] queries)
    {
        var result = 0L;
        var n = forward.Length;
        var curr = 0; // start house
        var prefixF = new long[n + 1];
        var prefixB = new long[n + 1];

        for (var i = 1; i <= n; i++)
        {
            prefixF[i] = prefixF[i - 1] + forward[i - 1];
            prefixB[i] = prefixB[i - 1] + backward[i % n];
        }

        foreach (var next in queries)
        {
            // time may be negative here
            var timeF = prefixF[next] - prefixF[curr];
            var timeB = prefixB[curr] - prefixB[next];

            // fix possible negative time
            timeF = timeF < 0 ? timeF + prefixF[^1] : timeF;
            timeB = timeB < 0 ? timeB + prefixB[^1] : timeB;

            result += Math.Min(timeF, timeB);
            curr = next;
        }

        return result;
    }
}