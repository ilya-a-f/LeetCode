public class Solution
{
    public int BalancedStringSplit(string s)
    {
        var balance = 0;

        return s.Count(c => (balance += (c == 'L' ? 1 : -1)) == 0);
    }
}