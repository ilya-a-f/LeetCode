public class Solution
{
    public string MergeAlternately(string word1, string word2) =>
        word1.Zip(word2).Aggregate(string.Empty,
            (r, p) => r += $"{p.First}{p.Second}") +
        word1[Math.Min(word1.Length, word2.Length)..] +
        word2[Math.Min(word1.Length, word2.Length)..] ;
}