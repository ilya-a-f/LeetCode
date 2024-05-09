public class Solution
{
    public int Reverse(int x)
    {
        if (x == int.MinValue)
            return 0;

        var result = 0;
        var sign = Math.Sign(x);
        x = Math.Abs(x);

        while (x > 0)
        {
            //Console.WriteLine($"result={result} x={x}");
            if (result > int.MaxValue / 10)
                return 0;
            result *= 10;
            result += x % 10;
            x /= 10;
            //Console.WriteLine($"result={result} x={x}");
        }

        return result * sign;
    }
}