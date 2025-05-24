public class Solution
{
    public IList<int> FindWordsContaining(string[] words, char x) =>
        words.SelectMany((w, i) => w.Contains(x) ? new[] { i } : []).ToList();
}