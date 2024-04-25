public class Solution
{
    public bool IsCircularSentence(string sentence) =>
        sentence[0] == sentence[^1] &&
        sentence.Zip(sentence.Skip(1), sentence.Skip(2))
            .All(p => p.Second != ' ' || p.Second == ' ' && p.First == p.Third);
}