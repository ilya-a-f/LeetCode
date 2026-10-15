public class Solution
{
    public bool MakePalindrome(string s)
    {
        var ops = 0;

        for (var i = 0; i < s.Length / 2; i++)
        {
            var j = s.Length - i - 1;
            ops += s[i] != s[j] ? 1 : 0;
        }

        return ops <= 2;
    }
}