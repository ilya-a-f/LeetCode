public class Solution
{
    public void ReverseWords(char[] s)
    {
        var span = s.AsSpan();

        for (int start = 0, end = 0; end <= s.Length; end++)
        {
            if (end == s.Length || s[end] == ' ')
            {
                span.Slice(start, end - start).Reverse();
                start = end + 1;
            }
        }

        span.Reverse();
    }
}