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
                var curLength = Math.Min(prevCount, currCount);
                maxLength = Math.Max(2 * curLength, maxLength);
            }
        }

        return maxLength;
    }
}