public class Solution
{
    public IList<string> GetLongestSubsequence(string[] words, int[] groups)
    {
        var result = new List<string>();

        foreach (var (word, group) in words.Zip(groups))
        {
            if (group == (result.Count & 1 ^ groups[0]))
            {
                result.Add(word);
            }
        }

        return result;
    }
}