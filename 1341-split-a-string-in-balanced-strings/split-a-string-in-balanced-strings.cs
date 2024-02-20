public class Solution
{
    public int BalancedStringSplit(string s)
    {
        var balance = 0;

        return s
            .Select(c => balance += c == 'L' ? 1 : -1)
            .Count(b => b == 0);
    }
}