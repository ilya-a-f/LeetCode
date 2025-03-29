public class Solution
{
    public bool CanPermutePalindrome(string s)
    {
        var chars = 0;

        foreach (var c in s)
            chars ^= 1 << c;

        return int.PopCount(chars) <= 1;
    }
}