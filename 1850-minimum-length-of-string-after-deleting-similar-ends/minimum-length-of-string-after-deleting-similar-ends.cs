public class Solution
{
    public int MinimumLength(string s)
    {
        var left = 0;
        var right = s.Length - 1;

        while (left < right)
        {
            if (s[left] != s[right])
            {
                break;                
            }

            var ch = s[left];

            while (left <= right && s[left] == ch)
            {
                left += 1;
            }

            while (left <= right && s[right] == ch)
            {
                right -= 1;
            }                        
        }

        return right - left + 1;
    }
}