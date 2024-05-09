public class Solution
{
    public IList<string> GetLongestSubsequence(string[] words, int[] groups, int? prev = null) =>
        words.Zip(groups).Where(p => prev != (prev = p.Second)).Select(p => p.First).ToList();
}