public class Solution
{
    const int Modulo = 1_000_000_007;

    public int SumOfBlocks(int n)
    {
        var sum = 0L;

        for (var i = 0; i < n; i++)
        {
            var product = 1L;
            var factor = i * (i + 1) / 2;

            for (var j = 0; j <= i; j++)
            {
                factor += 1;
                factor %= Modulo;

                product *= factor;
                product %= Modulo;
            }

            sum += product;
            sum %= Modulo;
        }

        return (int)sum;
    }
}