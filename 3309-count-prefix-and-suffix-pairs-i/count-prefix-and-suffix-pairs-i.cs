public class Solution
{
    public int CountPrefixSuffixPairs(string[] words) =>
    (
        from i1 in Enumerable.Range(0, words.Length)
        from i2 in Enumerable.Range(0, words.Length)
        where i1 < i2
        where words[i2].EndsWith(words[i1]) &&
            words[i2].StartsWith(words[i1])
        select 1
    ).Count();
}