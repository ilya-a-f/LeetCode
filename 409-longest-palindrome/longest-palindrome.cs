public class Solution
{
    public int LongestPalindrome(string s) =>
        BitOperations.PopCount(s.Aggregate(0ul, (a, c) => a ^ 1ul << c)) switch
        {
            0 => s.Length,
            var n => s.Length - n + 1,
        };
}