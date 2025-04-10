public class Solution
{
    public int SmallestNumber(int n, int t)
    {
        while (true)
        {
            var product = 1;

            for (var tmp = n; tmp > 0; tmp /= 10)
                product *= tmp % 10;

            if (product % t == 0)
                return n;

            n += 1;
        }
    }
}