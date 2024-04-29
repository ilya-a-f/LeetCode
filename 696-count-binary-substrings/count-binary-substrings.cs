public class Solution
{
    public int CountBinarySubstrings(string s)
    {
        var prevDigit = 0;
        var prevCount = 0;
        var currCount = 0;
        var result = 0;

        foreach (var d in s)
        {
            if (prevDigit != d)
            {
                prevCount = currCount;
                prevDigit = d;
                currCount = 0;
            }

            currCount += 1;

            var minCount = Math.Min(prevCount, currCount);
            if (currCount == minCount)
                result += 1;
        }

        return result;
    }
}