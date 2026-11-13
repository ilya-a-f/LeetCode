public class Solution
{
    public int MaxDistance(string[] words)
    {
        var result = 0;

        if (words[0] != words[^1])
            return words.Length;

        for (var i = 0; i < words.Length; i++)
        {
            if (words[i] != words[0])
                result = Math.Max(result, i + 1);

            if (words[i] != words[^1])
                result = Math.Max(result, words.Length - i);
        }

        return result;
    }
}