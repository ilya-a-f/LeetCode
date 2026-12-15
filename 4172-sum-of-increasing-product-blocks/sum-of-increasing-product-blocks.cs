public class Solution
{
    const int Modulo = 1_000_000_007;

    public int SumOfBlocks(int n)
    {
        var result = 0L;

        for (var i = 0; i < n; i++)
        {
            var factor = i * (i + 1) / 2 + 1;
            var product = 1L * factor;

            for (var j = 0; j < i; j++)
            {
                product *= ++factor;
                product %= Modulo;
            }

            result += product;
            result %= Modulo;
        }

        return (int)result;
    }
}