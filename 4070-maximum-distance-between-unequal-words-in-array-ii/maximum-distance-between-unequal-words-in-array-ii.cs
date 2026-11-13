public class Solution
{
    public int MaxDistance(string[] words)
    {
        var result = 0;
        var n = words.Length;

        if (words[0] != words[^1])
            return words.Length;

        for (var i = 0; i <= n / 2; i++)
        {
            var j = n - i - 1;

            if (words[j] != words[0])
                result = Math.Max(result, j + 1);

            if (words[i] != words[^1])
                result = Math.Max(result, n - i);
        }

        return result;
    }
}