public class Solution
{
    public int[] MaxDepthAfterSplit(string seq)
    {
        var depth = 0;
        var result = new List<int>(seq.Length);

        foreach (var c in seq)
        {
            if (c == '(')
                result.Add(++depth);
            else
                result.Add(depth--);
        }

        var halfDepth = result.Max() / 2;
        return result.Select(d => d > halfDepth ? 1 : 0).ToArray();
    }
}