public class Solution
{
    public string BaseNeg2(int n)
    {
        var result = string.Empty;
        if (n == 0)
            return "0";

        while (n != 0)
        {
            var (div, rem) = int.DivRem(n, -2);
            // Console.WriteLine($"n={n} div={div} rem={rem}");
            if (rem < 0)
            {
                div += 1;
                rem += 2;
            }

            result = rem + result;
            n = div;
        }

        return result;
    }
}