public class Solution
{
    public int SmallestNumber(int n, int t)
    {
        while (true)
        {
            var product = 1;

            for (var i = 1; i <= n; i *= 10)
                product *= n / i % 10;

            if (product % t == 0)
                return n;
            else
                n += 1;
        }
    }
}