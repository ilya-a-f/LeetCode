public class Solution
{
    public bool IsCircularSentence(string sentence)
    {
        var words = sentence.Split();
        return Enumerable.Range(0, words.Length)
            .All(i => words[i][^1] == words[(i + 1) % words.Length][0]);
    }
}