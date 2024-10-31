public class Solution
{
    public string SmallestGoodBase(string n)
    {
        var num = long.Parse(n);
        var result = long.MaxValue;
        var maxDigits = long.Log2(num) + 1;

        for (var digits = maxDigits; digits >= 2; digits--)
        {
            var baseLo = 2L;
            var baseHi = result;

            while (baseLo < baseHi)
            {
                var @base = baseLo + (baseHi - baseLo) / 2;
                var value = ConvertFromBase(digits, @base);

                if (value < num)
                    baseLo = @base + 1;
                else
                    baseHi = @base;
            }

            if (num == ConvertFromBase(digits, baseLo))
                result = Math.Min(result, baseLo);
        }

        return result.ToString();
    }

    private long ConvertFromBase(long digits, long @base)
    {
        var value = 1L;
        var multi = 1L;

        try
        {
            for (var i = 1; i < digits; i++)
            {
                multi = checked(multi * @base);
                value = checked(multi + value);
            }
        }
        catch (OverflowException)
        {
            return long.MaxValue;
        }

        return value;
    }
}