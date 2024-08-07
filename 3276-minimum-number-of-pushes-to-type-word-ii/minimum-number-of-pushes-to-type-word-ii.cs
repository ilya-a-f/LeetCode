public class Solution
{
    public int MinimumPushes(string word)
    {
        Span<int> freq = stackalloc int['z' - 'a' + 1];

        foreach (var chr in word)
            freq[chr - 'a'] += 1;

        freq.Sort();
        freq.Reverse();

        var result = 0;
        for (var i = 0; i < freq.Length; i++)
            result += freq[i] * (i / 8 + 1);

        return result;
    }
}