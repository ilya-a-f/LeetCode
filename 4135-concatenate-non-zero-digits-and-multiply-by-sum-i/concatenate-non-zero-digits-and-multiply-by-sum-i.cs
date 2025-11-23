public class Solution
{
    public long SumAndMultiply(int n)
    {
        var x = 0;
        var sum = 0;
        var digit = 1;

        while (n > 0)
        {
            (n, var r) = int.DivRem(n, 10);

            if (r != 0)
            {
                x += r * digit;
                sum += r;
                digit *= 10;
            }
        }

        return 1L * x * sum;
    }
}