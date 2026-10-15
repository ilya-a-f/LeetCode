public class Solution
{
    public bool MakePalindrome(string s)
    {
        var diff = 0;
        var left = 0;
        var right = s.Length - 1;

        for (; left < right; left++, right--)
        {
            diff += s[left] != s[right] ? 1 : 0;
        }

        return diff <= 2;
    }
}