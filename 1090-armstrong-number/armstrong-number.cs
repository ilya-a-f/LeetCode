public class Solution
{
    public bool IsArmstrong(int n)
    {
        var k = (int)Math.Log10(n) + 1;

        for (var i = n; i > 0; i /= 10)
            n -= (int)Math.Pow(i % 10, k);

        return n == 0;
    }
}