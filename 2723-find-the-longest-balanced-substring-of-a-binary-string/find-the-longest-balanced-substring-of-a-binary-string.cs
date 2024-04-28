public class Solution
{
    public int FindTheLongestBalancedSubstring(string s)
    {
        var prevCount = 0;
        var currCount = 0;
        var prevDigit = 0;
        var maxLength = 0;

        foreach (var c in s)
        {
            if (prevDigit != (prevDigit = c))
            {
                prevCount = currCount;
                currCount = 0;
            }

            currCount += 1;

            if (c == '1')
            {
                var curLength = Math.Min(prevCount, currCount);
                maxLength = Math.Max(2 * curLength, maxLength);
            }
        }

        return maxLength;
    }
}