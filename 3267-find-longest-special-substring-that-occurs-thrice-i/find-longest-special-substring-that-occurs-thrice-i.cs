public class Solution
{
    public int MaximumLength(string s)
    {
        for (var len = s.Length; len >= 0; len--)
            if (CheckLength(len))
                return len;

        return -1;

        bool CheckLength(int length)
        {
            Span<int> freq = stackalloc int['z' + 1];
            Span<int> special = stackalloc int['z' + 1];

            for (var i = 0; i < s.Length; i++)
            {
                // expand window
                freq[s[i]] += 1;

                // shrink window
                if (i - length >= 0)
                    freq[s[i - length]] -= 1;

                // if found special substring with length
                if (freq[s[i]] == length)
                    special[s[i]] += 1;

                // if special substring occurs 3 times
                if (special[s[i]] >= 3)
                    return true;
            }

            return false;
        }
    }
}