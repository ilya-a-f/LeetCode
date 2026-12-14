public class Solution
{
    public long CountValidSubstrings(string s)
    {
        var result = 0L;

        for (int left = 0, right = 0; right < s.Length; right++)
        {
            if (CharAt(right - 2) == 'a' &&
                CharAt(right - 1) == 'b' &&
                CharAt(right - 0) == 'c')
                left = right - 1;

            result += right - left + 1;
        }

        return result;

        char CharAt(int i) => i >= 0 && i < s.Length ? s[i] : '\0';
    }
}