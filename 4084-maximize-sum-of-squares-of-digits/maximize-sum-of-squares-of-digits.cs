public class Solution
{
    public string MaxSumOfSquares(int num, int sum)
    {
        var result = new char[num];
        Array.Fill(result, '0');
        var index = 0;

        while (sum > 0 && index < num)
        {
            var digit = Math.Min(9, sum);
            result[index++] = (char)(digit + '0');
            sum -= digit;
        }

        if (sum > 0)
            return string.Empty;
        else
            return new string(result);
    }
}