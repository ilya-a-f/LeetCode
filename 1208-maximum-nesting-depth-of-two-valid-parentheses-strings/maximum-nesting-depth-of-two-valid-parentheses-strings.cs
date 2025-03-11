public class Solution
{
    public int[] MaxDepthAfterSplit(string seq)
    {
        var depth = 0;
        var result = new int[seq.Length];

        for (var i = 0; i < seq.Length; i++)
        {
            if (seq[i] == '(')
                result[i] = ++depth;
            else
                result[i] = depth--;

            result[i] %= 2;
        }

        return result;
    }
}