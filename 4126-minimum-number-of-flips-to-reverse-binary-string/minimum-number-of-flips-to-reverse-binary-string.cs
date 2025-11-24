public class Solution
{
    public int MinimumFlips(int n)
    {
        var result = 0;
        var length = int.Log2(n) + 1;

        for (var i = 0; i < length; i++)
        {
            var left = n >> (length - i - 1) & 1;
            var right = n >> i & 1;
            result += left ^ right;
        }

        return result;
    }
}