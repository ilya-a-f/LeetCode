public class Solution
{
    public bool RepeatedSubstringPattern(string s)
    {
        var buffer = new StringBuilder(s.Length);

        for (var len = 1; len <= s.Length / 2; len++)
        {
            if (s.Length % len == 0)
            {
                buffer.Length = 0;
                var n = s.Length / len;
                var span = s.AsSpan(0, len);

                while (--n >= 0)
                    buffer.Append(span);

                if (buffer.Equals(s))
                    return true;
            }
        }

        return false; 
    }
}