public class Solution
{
    public int MaxDistance(string[] words)
    {
        var result = 0;
        var n = words.Length;

        for (var dist = n; dist > 1; dist--)
        {
            if (words[n - dist] != words[n - 1] ||
                words[dist - 1] != words[0])
                return dist;
        }

        return 0;
    }
}