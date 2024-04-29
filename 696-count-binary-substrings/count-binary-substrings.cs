public class Solution
{
    public int CountBinarySubstrings(string s)
    {
        var result = 0;
        var prevDigit = 0;
        var prevGroup = 0;
        var currGroup = 0;

        foreach (var currDigit in s)
        {
            if (prevDigit != currDigit)
            {
                prevGroup = currGroup;
                prevDigit = currDigit;
                currGroup = 0;
            }

            currGroup += 1;
            result += currGroup <= prevGroup ? 1 : 0;
        }

        return result;
    }
}