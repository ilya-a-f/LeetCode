public class Solution
{
    public int MaxNumberOfBalloons(string text, string word = "balloon") =>
        CountCharacters(text).Zip(CountCharacters(word)).Min(p =>
            p.Second != 0 ? p.First / p.Second : int.MaxValue);

    public int[] CountCharacters(string characters)
    {
        var counter = new int['z' - 'a' + 1];

        foreach (var ch in characters)
            counter[ch - 'a'] += 1;

        return counter;
    }
}