public class Solution
{
    public IList<int> FindWordsContaining(string[] words, char x) =>
        words.SelectMany((w, i) => Enumerable.Repeat(i, w.Contains(x) ? 1 : 0)).ToList();
}