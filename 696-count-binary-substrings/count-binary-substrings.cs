public class Solution
{
    public int CountBinarySubstrings(string s)
    {
        var result = 0;
        var prevDigit = 0;
        var prevCount = 0;
        var currCount = 0;

        foreach (var currDigit in s)
        {
            if (prevDigit != currDigit)
            {
                prevCount = currCount;
                prevDigit = currDigit;
                currCount = 0;
            }

            currCount += 1;
            result += currCount <= prevCount ? 1 : 0;
        }

        return result;
    }
}