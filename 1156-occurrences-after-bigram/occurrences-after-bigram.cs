public class Solution
{
    public string[] FindOcurrences(string text, string first, string second)
    {
        var words = text.Split();
        return words.Zip(words.Skip(1), words.Skip(2))
            .Where(p => p.First == first && p.Second == second)
            .Select(p => p.Third)
            .ToArray();
    }
}