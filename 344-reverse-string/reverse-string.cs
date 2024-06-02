public class Solution
{
    public void ReverseString(Span<char> s)
    {
        while (s.Length >= 2)
        {
            (s[0], s[^1]) = (s[^1], s[0]);
            s = s[1..^1];
        }
    }
}