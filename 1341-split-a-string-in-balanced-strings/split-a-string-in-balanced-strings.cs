public class Solution
{
    public int BalancedStringSplit(string s)
    {
        var result = 0;
        var balance = 0;

        foreach (var c in s)
        {
            balance += c == 'L' ? 1 : -1;
            result += balance == 0 ? 1 : 0;
        }

        return result;
    }
}