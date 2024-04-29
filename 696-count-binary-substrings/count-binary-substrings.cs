public class Solution
{
    public int CountBinarySubstrings(string s)
    {
        var result = 0;
        var prevDigit = 0;
        var prevCount = 0;
        var currCount = 0;

        foreach (var d in s)
        {
            if (prevDigit != d)
            {
                prevCount = currCount;
                prevDigit = d;
                currCount = 1;
            }
            else
            {
                currCount += 1;
            }
            
            result += currCount <= prevCount ? 1 : 0;
        }

        return result;
    }
}