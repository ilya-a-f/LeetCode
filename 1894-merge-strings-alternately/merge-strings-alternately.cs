public class Solution
{
    public string MergeAlternately(string word1, string word2) => word1.Zip(word2)
        .Aggregate(new StringBuilder(), (s, p) => s.Append(p.Item1).Append(p.Item2))
        .Append(word1[Math.Min(word1.Length, word2.Length)..])
        .Append(word2[Math.Min(word1.Length, word2.Length)..])
        .ToString();
}