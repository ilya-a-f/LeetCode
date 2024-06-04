using static System.Numerics.BitOperations;

public class Solution
{
    public int LongestPalindrome(string s) =>
        PopCount(s.Aggregate(0ul, (a, c) => a ^ 1ul << c)) switch
        {
            0 => s.Length,
            var n => s.Length - n + 1,
        };
}