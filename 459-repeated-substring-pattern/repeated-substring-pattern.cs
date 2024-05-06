public class Solution
{
    public bool RepeatedSubstringPattern(string s)
    {
        for (var len = 1; len <= s.Length / 2; len++)
        {
            if (s.Length % len == 0)
            {
                var equal = true;
                var n = s.Length / len;
                var span = s.AsSpan(0, len);

                for (var i = 1; i < n && equal; i++)
                    equal &= s.AsSpan(i * len, len).SequenceEqual(span);

                if (equal)
                    return true;
            }
        }

        return false; 
    }
}