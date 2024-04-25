public class Solution
{
    public bool IsCircularSentence(string sentence) =>
        sentence[0] == sentence[^1] && Enumerable
            .Range(1, sentence.Length - 1)
            .Where(i => char.IsWhiteSpace(sentence[i]))
            .All(i => sentence[i - 1] == sentence[i + 1]);
}
