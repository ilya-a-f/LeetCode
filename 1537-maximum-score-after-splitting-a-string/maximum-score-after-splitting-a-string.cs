public class Solution
{
    public int MaxScore(string s)
    {
        var left = 0;
        var right = s.Count(c => c == '1');
        var max = 0;

        foreach (var c in s.SkipLast(1))
        {
            if (c == '0')
            {
                left += 1;
            }
            else
            {
                right -= 1;
            }

            max = Math.Max(max, left + right);
        }

        return max;
    }
}