public class Solution
{
    public int MaxScore(string s)
    {
        var left = 0;
        var right = s.Count(c => c == '1');

        return s.SkipLast(1).Max(c =>
            (c == '0') ? (++left + right) : (--right + left));
    }
}