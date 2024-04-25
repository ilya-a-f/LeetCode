public class Solution
{
    public bool IsCircularSentence(string sentence) =>
        sentence.First() == sentence.Last() &&
        sentence.Zip(sentence.Skip(1), sentence.Skip(2))
            .All(p => p.Second != ' ' || p.Second == ' ' && p.First == p.Third);
}