public class Solution
{
    public int GetLeastFrequentDigit(int n)
    {
        var result = int.MaxValue;
        var digits = new int[10];

        for (; n > 0; n /= 10)
            digits[n % 10] += 1;

        for (var i = 0; i < digits.Length; i++)
        {
            if (digits[i] != 0 && result == int.MaxValue ||
                digits[i] != 0 && digits[i] < digits[result])
                result = i;
        }

        return result;
    }
}