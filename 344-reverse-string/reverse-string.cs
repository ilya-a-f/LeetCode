public class Solution
{
    public void ReverseString(char[] s)
    {
        var span = s.AsSpan();

        while (span.Length >= 2)
        {
            (span[0], span[^1]) = (span[^1], span[0]);
            span = span[1..^1];
        }
    }
}