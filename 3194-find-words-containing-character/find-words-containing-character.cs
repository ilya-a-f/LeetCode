public class Solution
{
    public IList<int> FindWordsContaining(string[] words, char x) =>
        words.SelectMany<string, int>((w, i) => w.Contains(x) ? [i] : []).ToList();
}