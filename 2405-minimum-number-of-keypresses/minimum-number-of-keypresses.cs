public class Solution
{
    public int MinimumKeypresses(string s)
    {
        var size = 'z' - 'a' + 1;
        Span<int> freq = stackalloc int[size];

        foreach (var c in s)
            freq[c - 'a'] += 1;

        freq.Sort();
        freq.Reverse();
        var index = 0;
        var result = 0;

        for (var presses = 1; presses <= 3; presses++)
        for (var c = 9; 0 < c && index < size; index++)
        {
            if (freq[index] > 0)
            {
                result += freq[index] * presses;
                c--;
            }
        }

        return result;
    }
}