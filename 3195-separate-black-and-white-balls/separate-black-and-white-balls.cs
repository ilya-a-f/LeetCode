public class Solution
{
    public long MinimumSteps(string s)
    {
        var left = -1;
        var right = s.Length;
        var result = 0L;

        while (++left < --right)
        {
            for (; left < right && s[left ] == '0'; ++left );
            for (; left < right && s[right] == '1'; --right);
            result += right - left;
        }

        return result;
    }
}