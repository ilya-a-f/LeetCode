public class Solution
{
    public string SmallestGoodBase(string n)
    {
        var num = long.Parse(n);
        var maxDigits = long.Log2(num) + 1;

        for (var digits = maxDigits; digits >= 2; digits--)
        {
            var baseLo = 2L;
            var baseHi = num;

            while (baseLo < baseHi)
            {
                var @base = baseLo + (baseHi - baseLo) / 2;
                var value = ConvertFromBase(digits, @base);

                if (value == num)
                    return @base.ToString();

                if (value < num)
                    baseLo = @base + 1;
                else
                    baseHi = @base;
            }
        }

        throw new Exception("Unreachable code");
    }

    private long ConvertFromBase(long digits, long @base)
    {
        var limit = long.MaxValue / @base;
        var value = 1L;
        var multi = 1L;

        for (var i = 1; i < digits; i++)
        {
            if (multi >= limit)
                return long.MaxValue;

            multi *= @base;
            value += multi;
        }

        return value;
    }
}