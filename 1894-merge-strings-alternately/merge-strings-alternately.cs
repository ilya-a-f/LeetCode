public class Solution
{
    public string MergeAlternately(string word1, string word2)
    {
        var result = new StringBuilder(word1.Length + word2.Length);
        var length = Math.Min(word1.Length, word2.Length);

        for (var i = 0; i < length; i++)
        {
            result.Append(word1[i]);
            result.Append(word2[i]);
        }

        result.Append(word1[length..]);
        result.Append(word2[length..]);

        return result.ToString();
    }
}