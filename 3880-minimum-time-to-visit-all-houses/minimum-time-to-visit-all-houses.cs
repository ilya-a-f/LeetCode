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

        for (int curr = 0, i = 0; i < queries.Length; i++)
        {
            var timeF = MoveForward (curr, queries[i]);
            var timeB = MoveBackward(curr, queries[i]);
            result += Math.Min(timeF, timeB);
            curr = queries[i];
        }

        return result;

        long MoveForward(int curr, int next) =>
            next > curr ?
            prefixF[next] - prefixF[curr] :
            prefixF[^1] - prefixF[curr] + prefixF[next];

        long MoveBackward(int curr, int next) =>
            next < curr ?
            prefixB[curr + 1] - prefixB[next + 1] :
            prefixB[curr + 1] + prefixB[^1] - prefixB[next + 1];
    }
}