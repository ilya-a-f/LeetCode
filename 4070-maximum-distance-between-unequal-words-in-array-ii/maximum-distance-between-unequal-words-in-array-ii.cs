public class Solution
{
    public int MaxDistance(string[] words)
    {
        var result = 0;
        var n = words.Length;

        for (var i = 0; i < n; i++)
        {
            var j = n - i - 1;

            if (words[i] != words[0] ||
                words[j] != words[0])
                return n - i;
        }

        return 0;
    }
}