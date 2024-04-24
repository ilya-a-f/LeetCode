public class Solution
{
    public int CountSymmetricIntegers(int low, int high)
    {
        var result = 0;

        for (var x = low; x <= high; x++)
        {
            var n = (int)Math.Log10(x) + 1;

            if (int.IsEvenInteger(n))
            {
                var sum1 = 0;
                var sum2 = 0;
                var s = x;
                n /= 2;

                //Console.WriteLine($"x={x} n={n}");
                while (s > 0)
                {
                    var b = n-- > 0;
                    // Console.WriteLine($"n={n} s={s} b={b} sum1={sum1} sum2={sum2}");
                    if (b)
                        sum1 += s % 10;
                    else
                        sum2 += s % 10;

                    s /= 10;                    
                }

                //Console.WriteLine($"x={x} sum1={sum1} sum2={sum2} {sum1==sum2}");

                if (sum1 == sum2)
                    result += 1;
            }
        }

        return result;
    }


}