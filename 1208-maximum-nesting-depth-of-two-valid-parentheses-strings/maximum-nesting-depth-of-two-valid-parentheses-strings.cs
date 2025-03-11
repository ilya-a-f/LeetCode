public class Solution
{
    public int[] MaxDepthAfterSplit(string seq)
    {
        int curDepth = 0, maxDepth = 0;
        var result = new int[seq.Length];

        for (var i = 0; i < seq.Length; i++)
        {
            if (seq[i] == '(')
                result[i] = ++curDepth;
            else
                result[i] = curDepth--;

            maxDepth = Math.Max(maxDepth, curDepth);
        }

        for (var i = 0; i < seq.Length; i++)
            result[i] = 2 * result[i] > maxDepth ? 1 : 0;

        return result;
    }
}