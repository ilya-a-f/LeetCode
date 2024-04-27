public class Solution
{
    public IList<string> RemoveAnagrams(string[] words) =>
    [
        words.First(),
        ..words
            .Skip(1)
            .Zip(words)
            .Where(p => string.Concat(p.First.Order()) != string.Concat(p.Second.Order()))
            .Select(p => p.First),
    ];
}