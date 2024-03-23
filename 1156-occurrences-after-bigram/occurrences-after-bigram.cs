public class Solution
{
    public string[] FindOcurrences(string text, string first, string second)
    {
        var words = text.Split();
        return words
            .Where((word, i) => i >= 2 &&
                words[i - 2] == first &&
                words[i - 1] == second)
            .ToArray();
    }
}