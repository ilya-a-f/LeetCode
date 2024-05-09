public class Solution
{
    public IList<string> GetLongestSubsequence(string[] words, int[] groups)
    {
        var prev = null as int?;
        var result = new List<string>(words.Length);

        for (var i = 0; i < words.Length; i++)
        {
            if (groups[i] != prev)
            {
                result.Add(words[i]);
                prev = groups[i];
            }
        }

        return result;
    }
}