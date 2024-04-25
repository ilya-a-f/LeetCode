public class Solution
{
    public bool IsCircularSentence(string sentence)
    {
        var words = sentence.Split();
        return words.Zip(words.Prepend(words.Last())).All(p =>
        {
            // Console.WriteLine($"{p.Second} {p.First}");
            return  p.Second.Last() == p.First.First();
        });
    }
}