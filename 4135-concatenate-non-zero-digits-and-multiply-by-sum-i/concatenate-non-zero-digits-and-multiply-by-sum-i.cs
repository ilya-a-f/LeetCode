public class Solution
{
    public long SumAndMultiply(int n)
    {
        var x = 0L;
        var sum = 0;
        var place = 1;

        for (; n > 0; n /= 10)
        {
            if (n % 10 != 0)
            {
                x += (n % 10) * place;
                sum += n % 10;
                place *= 10;
            }
        }

        return x * sum;
    }
}