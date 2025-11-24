public class Solution
{
    public int MinimumFlips(int n)
    {
        var result = 0;
        var digits = int.Log2(n) + 1;

        for (var i = 0; i < digits; i++)
        {
            var left = n >> (digits - i - 1) & 1;
            var right = n >> i & 1;
            result += left ^ right;
        }

        return result;
    }
}