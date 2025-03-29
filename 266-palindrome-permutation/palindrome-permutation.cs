public class Solution
{
    public bool CanPermutePalindrome(string s)
    {
        var freq = new Dictionary<char, int>();

        foreach (var c in s)
            freq[c] = freq.GetValueOrDefault(c) + 1;

        return freq.Values.Count(int.IsOddInteger) <= 1;
    }
}