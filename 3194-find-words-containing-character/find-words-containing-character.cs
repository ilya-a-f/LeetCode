public class Solution
{
    public IList<int> FindWordsContaining(string[] words, char x) =>
    (
        from _ in words.Index()
        where _.Item.Contains(x)
        select _.Index
    ).ToList();
}