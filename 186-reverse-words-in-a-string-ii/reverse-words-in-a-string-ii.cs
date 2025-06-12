public class Solution
{
    public void ReverseWords(char[] s)
    {
        var span = s.AsSpan();

        for (int start = 0, end = 0; end <= s.Length; end++)
        {
            if (end == s.Length || char.IsWhiteSpace(s[end]))
            {
                span[start..end].Reverse();
                start = end + 1;
            }
        }

        span.Reverse();
    }
}