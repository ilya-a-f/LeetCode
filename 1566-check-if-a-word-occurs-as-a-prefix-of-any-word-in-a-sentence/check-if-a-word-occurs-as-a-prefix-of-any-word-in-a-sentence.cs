public class Solution
{
    public int IsPrefixOfWord(string sentence, string searchWord) => sentence
        .Split()
        .Select((w, i) => (word: w, index: i + 1))
        .Where(p => p.word.StartsWith(searchWord))
        .Select(p => p.index)
        .FirstOrDefault(-1);
}