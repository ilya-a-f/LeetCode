public class Solution
{
    public int CountValidPrefixes(string s)
    {
        var result = 0;
        var balance = 0;

        foreach (var c in s)
        {
            balance += c == '1' ? +1 : -1;
            if (Math.Abs(balance) <= 1)
                result += 1;
        }

        return result;
    }
}