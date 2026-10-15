public class Solution
{
    public bool MakePalindrome(string s)
    {
        var ops = 0;

        for (var i = 0; i < s.Length / 2; i++)
        {
            var j = s.Length - i - 1;

            if (s[i] != s[j] && ++ops > 2)
                return false;
        }

        return true;
    }
}