public class Solution
{
    public int MaxNumberOfBalloons(string text)
    {
        var freq = new int['z' + 1];

        foreach (var c in text)
            freq[c] += 1;

        return new[]
        {
            freq['b'],
            freq['a'],
            freq['l'] / 2,
            freq['o'] / 2,
            freq['n'],
        }.Min();
    }
}