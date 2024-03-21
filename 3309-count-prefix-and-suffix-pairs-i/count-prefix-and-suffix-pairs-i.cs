public class Solution
{
    public int CountPrefixSuffixPairs(string[] words) =>
    (
        from i1 in Enumerable.Range(0, words.Length - 1)
        from i2 in Enumerable.Range(i1 + 1, words.Length - i1 - 1)
        select new { str1 = words[i1], str2 = words[i2] }
    ).Count(p => p.str2.StartsWith(p.str1) && p.str2.EndsWith(p.str1));
}