public class Solution
{
    public int MaxScore(string s)
    {
        var score = s.Count(c => c == '1');
        return s.SkipLast(1).Max(c => c == '0' ? ++score : --score);
    }
}