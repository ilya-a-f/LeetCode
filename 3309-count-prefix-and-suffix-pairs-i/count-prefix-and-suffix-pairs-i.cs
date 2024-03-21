public class Solution
{
    public int CountPrefixSuffixPairs(string[] words) =>
    (
        from i1 in Enumerable.Range(0, words.Length)
        from i2 in Enumerable.Range(0, words.Length)
        where i1 < i2
        let str1 = words[i1]
        let str2 = words[i2]
        where str2.StartsWith(str1) && str2.EndsWith(str1)
        select 1
    ).Count();
}