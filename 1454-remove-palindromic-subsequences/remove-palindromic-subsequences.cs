public class Solution
{
    public int RemovePalindromeSub(string s) =>
        s.Reverse().SequenceEqual(s) ? 1 : 2;
}