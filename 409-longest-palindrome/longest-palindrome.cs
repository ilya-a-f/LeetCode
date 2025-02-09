public class Solution
{
    public int LongestPalindrome(string s)
    {
        var letters = s.Aggregate(0ul, (a, c) => a ^ 1ul << c);
        var n = BitOperations.PopCount(letters);
        return Math.Min(s.Length, s.Length - n + 1);
    }
}