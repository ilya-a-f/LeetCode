public class Solution
{
    public string MergeAlternately(string word1, string word2)
    {
        
        var result = word1.Zip(word2)
            .Aggregate(new StringBuilder(), (sb, pair) => sb.Append([pair.First, pair.Second]));
/*
        for (var i = 0; i < length; i++)
        {
            result.Append(word1[i]);
            result.Append(word2[i]);
        }
        */

        var length = Math.Min(word1.Length, word2.Length);
        result.Append(word1[length..]);
        result.Append(word2[length..]);

        return result.ToString();
    }
}