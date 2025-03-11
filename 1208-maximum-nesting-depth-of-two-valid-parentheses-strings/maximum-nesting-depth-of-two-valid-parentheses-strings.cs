public class Solution
{
    public int[] MaxDepthAfterSplit(string seq)
    {
        int maxDepth = 0, curDepth = 0;
        var result = new int[seq.Length];

        for (var i = 0; i < seq.Length; i++)
        {
            if (seq[i] == '(')
                result[i] = ++curDepth;
            else
                result[i] = curDepth--;

            maxDepth = Math.Max(maxDepth, curDepth);
        }

        foreach (ref var res in result.AsSpan())
            res = res > maxDepth / 2 ? 1 : 0;

        return result;
    }
}