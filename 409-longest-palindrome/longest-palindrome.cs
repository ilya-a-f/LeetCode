using static System.Numerics.BitOperations;

public class Solution
{
    public int LongestPalindrome(string s) => s.Length -
        Math.Max(0, PopCount(s.Aggregate(0ul, (a, c) => a ^ 1ul << c)) - 1);
}