public class Solution
{
    public int CountValidPrefixes(string s)
    {
        var count0 = 0;
        var count1 = 0;
        var result = 0;

        foreach (var c in s)
        {
            count0 += c == '0' ? 1 : 0;
            count1 += c == '1' ? 1 : 0;

            if (Math.Abs(count1 - count0) <= 1)
                result += 1;
        }

        return result;
    }
}