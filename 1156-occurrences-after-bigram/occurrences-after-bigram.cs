public class Solution
{
    public string[] FindOcurrences(string text, string first, string second)
    {
        var words = text.Split();
        return Enumerable.Range(2, words.Length - 2)
            .Where(i => words[i - 2] == first && words[i - 1] == second)
            .Select(i => words[i])
            .ToArray();
    }
}