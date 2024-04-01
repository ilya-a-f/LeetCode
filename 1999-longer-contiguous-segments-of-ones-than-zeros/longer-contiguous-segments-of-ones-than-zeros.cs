public class Solution
{
    public bool CheckZeroOnes(string s)
    {
        var (cur0, max0) = (0, 0);
        var (cur1, max1) = (0, 0);

        foreach (var c in s)
        {
            cur0 = c == '0' ? cur0 + 1 : 0;
            cur1 = c == '1' ? cur1 + 1 : 0;

            max0 = Math.Max(max0, cur0);
            max1 = Math.Max(max1, cur1);
        }

        return max1 > max0;
    }
}