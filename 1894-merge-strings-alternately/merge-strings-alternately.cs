public class Solution
{
    public string MergeAlternately(string word1, string word2)
    {
        var result = new StringBuilder(word1.Length + word2.Length);

        var i1 = 0;
        var i2 = 0;

        while (i1 < word1.Length || i2 < word2.Length)
        {
            if (i1 < word1.Length)
            {
                result.Append(word1[i1++]);
            }

            if (i2 < word2.Length)
            {
                result.Append(word2[i2++]);
            }
        }

        return result.ToString();
    }
}