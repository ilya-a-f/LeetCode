public class Solution
{
    public bool CanPermutePalindrome(string s) =>
        s.Aggregate(0, (a, c) => a ^ 1 << c, a => int.PopCount(a) <= 1);
}