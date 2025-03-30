public class Solution
{
    public int ShortestWay(string source, string target)
    {
        if (target.Except(source).Any())
        {
            return -1;
        }

        var idx = 0;
        var len = source.Length;

        foreach (var chr in target)
        {
            while (source[idx++ % len] != chr);
        }

        return (idx + len - 1) / len;
    }
}