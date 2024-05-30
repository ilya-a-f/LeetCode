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
            var freq = new Dictionary<char, int>();
            var special = new Dictionary<char, int>();

            for (var i = 0; i < s.Length; i++)
            {
                freq.TryAdd(s[i], 0);
                special.TryAdd(s[i], 0);

                // expand window
                freq[s[i]] += 1;

                // shrink window
                if (i - length >= 0 && --freq[s[i - length]] == 0)
                    freq.Remove(s[i - length]);

                // if found special substring with length
                if (freq.Count == 1 && i >= length - 1)
                    special[s[i]] += 1;

                // if special substring occurs 3 times
                if (special[s[i]] >= 3)
                    return true;
            }

            return false;
        }
    }
}