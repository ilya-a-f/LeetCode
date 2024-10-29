public class Solution
{
    public bool IsArmstrong(int n)
    {
        var k = (int)Math.Log10(n) + 1;

        for (var m = n; m > 0; m /= 10)
            n -= (int)Math.Pow(m % 10, k);

        return n == 0;
    }
}