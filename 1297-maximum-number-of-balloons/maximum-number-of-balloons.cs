public class Solution
{
    public int MaxNumberOfBalloons(string text, string word = "balloon") =>
        CountCharacters(text)
            .Zip(CountCharacters(word))
            .Where(p => p.Second != 0)
            .Min(p => p.First / p.Second);

    public int[] CountCharacters(string characters)
    {
        var counter = new int['z' - 'a' + 1];
        foreach (var ch in characters)
            counter[ch - 'a'] += 1;
        return counter;
    }
}