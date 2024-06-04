using static System.Numerics.BitOperations;

public class Solution
{
    public int LongestPalindrome(string s) =>
        Math.Min(s.Length, 1 + s.Length - PopCount(s.Aggregate(0ul, (a, c) => a ^ 1ul << c)));
}