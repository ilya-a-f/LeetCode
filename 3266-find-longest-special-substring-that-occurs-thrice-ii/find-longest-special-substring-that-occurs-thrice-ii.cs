public class Solution
{
    public int MaximumLength(string s)
    {
        var left = 0;
        var right = s.Length;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckLength(mid))
                left = mid + 1;
            else
                right = mid - 1;
        }

        return right;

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