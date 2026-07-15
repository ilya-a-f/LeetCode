public class Solution
{
    public int MaxDigitRange(int[] nums)
    {
        var result = 0;
        var maxRange = int.MinValue;

        foreach (var num in nums)
        {
            var range = GetDigitRange(num);

            if (range > maxRange)
            {
                result = 0;
                maxRange = range;
            }

            if (range == maxRange)
                result += num;
        }

        return result;

        int GetDigitRange(int num)
        {
            var min = int.MaxValue;
            var max = int.MinValue;

            while (num > 0)
            {
                (num, var digit) = int.DivRem(num, 10);
                min = Math.Min(min, digit);
                max = Math.Max(max, digit);
            }

            return max - min;
        }
    }
}