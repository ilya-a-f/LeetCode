public class Solution
{
    public IList<string> GetLongestSubsequence(string[] words, int[] groups, int? pre = null) =>
        words.Zip(groups).Where(p => pre != (pre = p.Second)).Select(p => p.First).ToList();
}