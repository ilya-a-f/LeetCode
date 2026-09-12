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
            prefixF[i] = forward [i - 1] + prefixF[i - 1];
            prefixB[i] = backward[i - 1] + prefixB[i - 1];
        }

        for (int prev = 0, i = 0; i < queries.Length; i++)
        {
            var timeF = MoveForward (prev, queries[i]);
            var timeB = MoveBackward(prev, queries[i]);
            result += Math.Min(timeF, timeB);
            prev = queries[i];
        }

        return result;

        long MoveForward(int from, int to) =>
            to > from ? prefixF[to] - prefixF[from] :
            prefixF[^1] - prefixF[from] + prefixF[to];

        long MoveBackward(int from, int to) =>
            to < from ? prefixB[from + 1] - prefixB[to + 1] :
            prefixB[from + 1] + prefixB[^1] - prefixB[to + 1];
    }
}