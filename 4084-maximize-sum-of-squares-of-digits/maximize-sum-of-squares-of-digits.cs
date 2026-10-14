public class Solution
{
    public string MaxSumOfSquares(int num, int sum)
    {
        if (sum > 9 * num)
            return string.Empty;

        var result = new char[num];
        Array.Fill(result, '0');
        var index = 0;

        while (sum > 0 && index < num)
        {
            var digit = Math.Min(9, sum);
            result[index++] = (char)(digit + '0');
            sum -= digit;
        }

        return new string(result);
    }
}