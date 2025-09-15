public class Solution
{
    public int CanBeTypedWords(string text, string brokenLetters)
    {
        var set = brokenLetters.ToHashSet();
        var words = text.Split();
        return words.Count(word =>
            word.All(letter => !set.Contains(letter)));
    }
}