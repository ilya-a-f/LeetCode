public class Solution
{
    public int LongestPalindrome(string s)
    {
        var letters = 0ul;

        foreach (var c in s)
            letters ^= 1ul << c;
        
        var n = BitOperations.PopCount(letters);
        return Math.Min(s.Length, s.Length - n + 1);
    }
}