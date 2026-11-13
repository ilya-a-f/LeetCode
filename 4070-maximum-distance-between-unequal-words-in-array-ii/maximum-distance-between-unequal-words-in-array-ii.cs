public class Solution
{
    public int MaxDistance(string[] words)
    {
        var result = 0;
        var n = words.Length;

        for (var dist = n; dist > 0; dist--)
        {
            if (words[n - 1] != words[n - dist] ||
                words[0]  != words[dist - 1])
                return dist;
        }

        return 0;
    }
}