public class Solution
{
    public long MinTotalTime(int[] forward, int[] backward, int[] queries)
    {
        var result = 0L;
        var current = 0;
        var n = forward.Length;
        var forwardSums = new long[n + 1];
        var backwardSums = new long[n + 1];

        for (var i = 1; i < forwardSums.Length; i++)
        {
            var j = (i - 1); 
            forwardSums[i] = forward[j] + forwardSums[i - 1];
            backwardSums[i] = backward[j] + backwardSums[i - 1];
        }

        //Console.WriteLine(string.Join(",", forwardSums));
        //Console.WriteLine(string.Join(",", backwardSums));


        foreach (var next in queries)
        {
            var op1 = MoveForward(current, next);
            var op2 = MoveBackward(current, next);
            result += Math.Min(op1, op2);
            current = next;
        }

        return result;

        long MoveForward(int current, int next)
        {
            if (next > current)
                return forwardSums[next] - forwardSums[current];
            else           
                return forwardSums[^1] - forwardSums[current] + forwardSums[next];
        }

        long MoveBackward(int current, int next)
        {
            if (next < current)
                return backwardSums[current + 1] - backwardSums[next + 1];
            else
                return backwardSums[current + 1] + backwardSums[^1] - backwardSums[next + 1];
        }
    }
}