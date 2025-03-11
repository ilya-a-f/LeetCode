public class Solution
{
    public int[] MaxDepthAfterSplit(string seq)
    {
        var depth = 0;
        var result = new int[seq.Length];

        for (var i = 0; i < seq.Length; i++)
        {
            //if (seq[i] == '(')
                result[i] = (seq[i] + i) % 2;// ++depth % 2;
            //else
             //   result[i] = depth-- % 2;
        }

        return result;
    }
}