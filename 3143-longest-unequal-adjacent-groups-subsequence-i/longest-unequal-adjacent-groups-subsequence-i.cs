public class Solution
{
    public IList<string> GetLongestSubsequence(string[] words, int[] groups)
    {
        var result = new List<string>();

        for (var i = 0; i < words.Length; i++)
        {
            if (groups[i] == (result.Count & 1 ^ groups[0]))
            {
                result.Add(words[i]);
            }
        }

        return result;
    }
}