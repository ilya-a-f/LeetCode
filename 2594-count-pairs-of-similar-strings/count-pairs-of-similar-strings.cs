public class Solution
{
    public int SimilarPairs(string[] words)
    {
        var result =
            from i in Enumerable.Range(0, words.Length)
            let word1 = words[i].ToHashSet()
            from word2 in words[(i+1)..]
            where word1.SetEquals(word2)
            select (word1, word2);

        return result.Count();
    }
}