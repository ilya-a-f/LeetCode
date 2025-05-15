public class Solution
{
    public IList<string> GetLongestSubsequence(string[] words, int[] groups)
    {
        var result = new List<string>();
        result.Add(words[0]);
        var prev = groups[0];

        for (var i = 1; i < words.Length; i++)
        {
            if (groups[i] != prev)
            {
                prev = groups[i];
                result.Add(words[i]);
            }
        }

        return result;
    }
}