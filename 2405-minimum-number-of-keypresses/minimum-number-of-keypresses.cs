public class Solution
{
    public int MinimumKeypresses(string s)
    {
        var size = 'z' - 'a' + 1;
        Span<int> freq = stackalloc int[size];

        foreach (var c in s)
            freq[c - 'a'] += 1;

        var index = 0;
        var result = 0;
        freq.Sort((a, b) => b - a);

        for (var presses = 1; presses <= 3; presses++)
        for (var n = 9; 0 < n && index < size; index++)
        {
            if (freq[index] > 0)
            {
                result += presses * freq[index];
                n--;
            }
        }

        return result;
    }
}