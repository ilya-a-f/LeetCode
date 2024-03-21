public class Solution
{
    public int CountPrefixSuffixPairs(string[] words) =>
    (
        from i in Enumerable.Range(0, words.Length - 1)
        from j in Enumerable.Range(i + 1, words.Length - i - 1)
        where words[j].EndsWith(words[i]) &&
            words[j].StartsWith(words[i])
        select 1
    ).Count();
}