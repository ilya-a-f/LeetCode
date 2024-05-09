public class Solution
{
    public IList<string> GetLongestSubsequence(string[] words, int[] groups, int? prev = null) =>
        words.Zip(groups).Where(p =>
        {
            var res = p.Second != prev;
            if (res)
                prev = p.Second;
            return res;
        }).Select(p => p.First).ToList();
}