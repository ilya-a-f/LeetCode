public class Solution
{
    public int FindTheLongestBalancedSubstring(string s)
    {
        var prevDigit = 0;
        var prevCount = 0;
        var currCount = 0;
        var maxLength = 0;

        foreach (var d in s)
        {
            if (prevDigit != d)
            {
                prevCount = currCount;
                prevDigit = d;
                currCount = 0;
            }

            currCount += 1;

            if (d == '1')
            {
                var minLength = Math.Min(prevCount, currCount);
                maxLength = Math.Max(maxLength, minLength * 2);
            }
        }

        return maxLength;
    }
}