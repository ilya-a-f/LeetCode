public class Solution
{
    public int CountSymmetricIntegers(int low, int high)
    {
        var result = 0;

        for (var x = low; x <= high; x++)
        {
            var n = (int)Math.Log10(x) + 1;

            if (int.IsOddInteger(n))
                continue;

            var sum = 0;

            for (var i = 1; i <= n; i++)
            {
                var d = x / (int)Math.Pow(10, n - i) % 10;
                sum += (i <= n / 2) ? d : -d;
            }

            result += sum == 0 ? 1 : 0;
        }

        return result;
    }
}