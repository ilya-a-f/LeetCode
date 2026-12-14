public class Solution
{
    public long CountValidSubstrings(string s)
    {
        var result = 0L;

        for (int left = 0, right = 0; right < s.Length; right++)
        {
            if (right >= 2 &&
                s[right - 2] == 'a' &&
                s[right - 1] == 'b' &&
                s[right - 0] == 'c')
                left = right - 1;

            result += right - left + 1;
        }

        return result;
    }
}