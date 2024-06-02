public class Solution
{
    public void ReverseString(Span<char> s)
    {
        if (s.Length >= 2)
        {
            (s[0], s[^1]) = (s[^1], s[0]);
            ReverseString(s[1..^1]);
        }
    }
}