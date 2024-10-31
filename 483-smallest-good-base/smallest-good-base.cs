public class Solution
{
    public string SmallestGoodBase(string n)
    {
        var num = long.Parse(n);
        var result = long.MaxValue;
        var maxDigits = long.Log2(num) + 1;

        for (var digits = 2; digits <= maxDigits; digits++)
        {
            var baseLo = 2L;
            var baseHi = result;

            while (baseLo < baseHi)
            {
                var @base = baseLo + (baseHi - baseLo) / 2;
                var value = ConvertFromBase(digits, @base);

                if (value == num)
                {

                }

                if (value < num)
                    baseLo = @base + 1;
                else if (value > num)
                    baseHi = @base;
                else
                {
                    result = Math.Min(result, @base);
                    break;
                }
            }
        }

        return result.ToString();
    }

    private long ConvertFromBase(int digits, long @base)
    {
        var value = 1L;
        var multi = 1L;
        var limit = long.MaxValue / @base;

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