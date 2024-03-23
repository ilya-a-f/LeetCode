public class Solution
{
    public string[] FindOcurrences(string text, string first, string second)
    {
        var words = text.Split();
        return words.Zip(words.Skip(1), words.Skip(2))
            .Where(w => w.First == first && w.Second == second)
            .Select(w => w.Third)
            .ToArray();
    }
}