public class Solution
{
    public string MergeAlternately(string word1, string word2)
    {
        var result = new StringBuilder(word1.Length + word2.Length);
        var i = 0;

        while (i < word1.Length || i < word2.Length)
        {
            if (i < word1.Length)
            {
                result.Append(word1[i]);
            }

            if (i < word2.Length)
            {
                result.Append(word2[i]);
            }

            i += 1;
        }

        return result.ToString();
    }
}