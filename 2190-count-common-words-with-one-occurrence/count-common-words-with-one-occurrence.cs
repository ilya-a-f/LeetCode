public class Solution
{
    public int CountWords(string[] words1, string[] words2) => words1
        .GroupBy(word1 => word1)
        .GroupJoin(words2, gr1 => gr1.Key, word2 => word2, (gr1, gr2) => (gr1, gr2))
        .Count(gr => gr.Item1.Count() == 1 && gr.Item2.Count() == 1);
}