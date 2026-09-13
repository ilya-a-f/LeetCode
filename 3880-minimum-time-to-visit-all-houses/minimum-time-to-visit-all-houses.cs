public class Solution
{
    public long MinTotalTime(int[] forward, int[] backward, int[] queries)
    {
        var result = 0L;
        var n = forward.Length;
        var prefixF = new long[n + 1];
        var prefixB = new long[n + 1];

        for (var i = 1; i <= n; i++)
        {
            prefixF[i] = prefixF[i - 1] + forward[i - 1];
            prefixB[i] = prefixB[i - 1] + backward[i % n];
        }

        Console.WriteLine(string.Join(",", prefixB));

        foreach (var (curr, next) in queries.Prepend(0).Zip(queries))
        {
            var timeF = prefixF[next] - prefixF[curr];
            var timeB = prefixB[curr] - prefixB[next];

            timeF = (timeF + prefixF[^1]) % prefixF[^1];
            timeB = (timeB + prefixB[^1]) % prefixB[^1];

            result += Math.Min(timeF, timeB);
        }

        return result;
    }
}