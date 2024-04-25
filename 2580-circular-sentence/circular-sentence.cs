public class Solution
{
    public bool IsCircularSentence(string sentence)
    {
        var words = sentence.Split();
        return words.Zip(words.Prepend(words[^1])).All(p => p.Second[^1] == p.First[0]);
    }
}