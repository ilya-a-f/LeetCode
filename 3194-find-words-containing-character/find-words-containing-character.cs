public class Solution
{
    public IList<int> FindWordsContaining(string[] words, char x) =>
        Enumerable.Range(0, words.Length)
            .Where(i => words[i].Contains(x))
            .ToList();
}