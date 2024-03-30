public class Solution
{
    public int IsPrefixOfWord(string sentence, string searchWord)
    {
        var words = sentence.Split();
        var index = Array.FindIndex(words, word => word.StartsWith(searchWord));
        return index != -1 ? index + 1 : -1;
    }
}