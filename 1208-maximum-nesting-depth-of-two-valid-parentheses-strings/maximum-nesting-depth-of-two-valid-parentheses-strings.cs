public class Solution
{
    public int[] MaxDepthAfterSplit(string seq)
    {
        var maxDepth = 0;
        var curDepth = 0;
        var depths = new int[seq.Length];
        var result = new int[seq.Length];

        for (var i = 0; i < seq.Length; i++)
        {
            if (seq[i] == '(')
                depths[i] = ++curDepth;
            else
                depths[i] = curDepth--;

            maxDepth = Math.Max(maxDepth, curDepth);
        }

        for (var i = 0; i < seq.Length; i++)
            result[i] = depths[i] > maxDepth / 2 ? 1 : 0;

        return result;
    }
}