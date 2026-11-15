public class Solution
{
    public int MinimumKeypresses(string s)
    {
        var mapped = 0;
        var result = 0;
        var size = 'z' - 'a' + 1;
        Span<int> freq = stackalloc int[size];

        foreach (var c in s)
            freq[c - 'a'] += 1;

        freq.Sort((a, b) => b - a);

        foreach (var f in freq)
        {
            mapped += 1;
            var presses = (mapped + 8) / 9;
            result += f * presses;
        }

        return result;
    }
}