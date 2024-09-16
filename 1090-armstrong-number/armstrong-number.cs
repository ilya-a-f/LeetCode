public class Solution
{
    public bool IsArmstrong(int n)
    {
        var s = 0d;
        var k = (int)Math.Log10(n) + 1;

        for (var i = n; i > 0; i /= 10)
            s += Math.Pow(i % 10, k);

        return s == n;
    }
}