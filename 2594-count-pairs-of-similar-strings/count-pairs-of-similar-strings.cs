public class Solution
{
    public int SimilarPairs(string[] words)
    {
        var result =
            from word1 in words
            let letters1 = word1.ToHashSet()
            from word2 in words
            where !letters1.SetEquals(word2)
            select (word1, word2);

        return words.Length * (words.Length - 1) / 2 - result.Count() / 2;
    }
}