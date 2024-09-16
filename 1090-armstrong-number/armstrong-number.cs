public class Solution
{
    public bool IsArmstrong(int n)
    {
        double sum = 0;
        double num = n;
        var k = (int)Math.Log10(n) + 1;

        while (n > 0)
        {
            (n, var d) = int.DivRem(n, 10);
            sum += Math.Pow(d, k);
        }

        return sum == num;
    }
}