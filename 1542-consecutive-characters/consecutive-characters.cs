public class Solution
{
    public int MaxPower(string s)
    {
        var maxPower = 0;
        var curPower = 0;
        var prevChar = 0;

        foreach (var curChar in s)
        {
            curPower = curChar == prevChar ? curPower + 1 : 1;
            prevChar = curChar;
            maxPower = Math.Max(maxPower, curPower);
        }

        return maxPower;
    }
}