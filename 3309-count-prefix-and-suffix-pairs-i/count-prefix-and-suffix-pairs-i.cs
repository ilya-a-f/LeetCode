public class Solution
{
    public int CountPrefixSuffixPairs(string[] words) =>
    (
        from i1 in Enumerable.Range(0, words.Length - 1)
        from i2 in Enumerable.Range(i1 + 1, words.Length - i1 - 1)
        let str1 = words[i1]
        let str2 = words[i2]
        where str2.StartsWith(str1) && str2.EndsWith(str1)
        select 1
    ).Count();
}