public class Solution
{
    public int Reverse(int x)
    {
        try
        {
            var result = 0;

            for (var n = x; n != 0; n /= 10)
            {
                //Console.WriteLine($"n={n} n%10={n % 10} result={result * 10 + n % 10}");
                if (result > int.MaxValue / 10 || result < int.MinValue / 10)
                    return 0;
                result = result * 10 + n % 10;
            }

            return result;
        }
        catch (OverflowException)
        {
            return -1;
        }
    }
}