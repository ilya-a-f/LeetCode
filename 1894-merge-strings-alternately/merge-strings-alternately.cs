public class Solution
{
    public string MergeAlternately(string word1, string word2) => word1.Zip(word2)
        .Aggregate("", (agg, p) => agg += $"{p.First}{p.Second}") +
        word1[Math.Min(word1.Length, word2.Length)..] +
        word2[Math.Min(word1.Length, word2.Length)..];
}