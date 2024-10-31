public class Solution
{
    public string SmallestGoodBase(string n)
    {
        var num = long.Parse(n);
        var result = long.MaxValue;
        var maxDigits = long.Log2(num) + 1;

        for (var digits = 2; digits <= maxDigits; digits++)
        {
            var left = 2L;
            var right = result;

            while (left < right)
            {
                var mid = left + (right - left) / 2;
                var value = ConvertFromBase(digits, mid);

                if (value < num)
                    left = mid + 1;
                else
                    right = mid;
            }

            if (ConvertFromBase(digits, left) == num)
                result = Math.Min(result, left);
        }

        return result.ToString();
    }

    private long ConvertFromBase(int digits, long @base)
    {
        var value = 1L;
        var multi = 1L;

        try
        {
            for (var i = 1; i < digits; i++)
            {
                multi = checked(@base * multi);
                value = checked(value + multi);
            }
        }
        catch (OverflowException)
        {
            return long.MaxValue;
        }

        return value;
    }
}