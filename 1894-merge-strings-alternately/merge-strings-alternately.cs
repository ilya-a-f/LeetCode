public class Solution
{
    public string MergeAlternately(string word1, string word2) => new StringBuilder()
        .AppendJoin(string.Empty, word1.Zip(word2, (a, b) => $"{a}{b}"))
        .Append(word1[Math.Min(word1.Length, word2.Length)..])
        .Append(word2[Math.Min(word1.Length, word2.Length)..])
        .ToString();
}