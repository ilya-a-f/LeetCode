public class Solution
{
    public string SmallestGoodBase(string n)
    {
        var num = decimal.Parse(n);
        var result = num - 1;

        for (var digits = 2; digits < 100; digits++)
        {
            //Console.WriteLine($"digits={digits}");
            var left = 2m;
            var right = result;

            while (left < right)
            {
                var mid = decimal.Floor((left + right) / 2);
                var value = ConvertFromBase(digits, mid);
                //Console.WriteLine("value="+ value);

                if (value < num)
                    left = mid + 1;
                else
                    right = mid;
            }

            //Console.WriteLine($"Found={left} Convert={ConvertFromBase(digits, left)} num={num}");

            if (ConvertFromBase(digits, left) == num)
                result = Math.Min(result, left);
            
            //Console.WriteLine($"result={result}");
        }

        return result.ToString();
    }

    private decimal ConvertFromBase(int digits, decimal @base)
    {
        //Console.WriteLine($"$called cfb {digits} {@base}");
        var value = 0m;
        var multi = 1m;

        try
        {
            for (var i = 0; i < digits; i++)
            {
                //Console.WriteLine(i);
                value += multi;
                multi *= @base;
            }
        }
        catch(OverflowException)
        {
            return decimal.MaxValue;
        }

        //Console.WriteLine($"digits={digits}, base={@base}, value={value}");
        return value;
    }
}