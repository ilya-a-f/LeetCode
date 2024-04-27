public class Solution
{
    public IList<string> RemoveAnagrams(string[] words) =>
    [
        ..words.Prepend(string.Empty).Zip(words)
            .Where(p => string.Concat(p.First.Order()) != string.Concat(p.Second.Order()))
            .Select(p => p.Second),
    ];
}