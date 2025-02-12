public class Solution
{
    public int MaximumSum(int[] nums)
    {
        var dict = new Dictionary<int, int>();
        var result = -1;

        foreach (var num in nums)
        {
            var sum = SumOfDigits(num);

            if (!dict.TryGetValue(sum, out var prev))
            {
                dict[sum] = num;
            }
            else
            {
                result = Math.Max(result, num + prev);
                dict[sum] = Math.Max(prev, num);
            }
        }

        return result;
    }

    public int SumOfDigits(int num)
    {
        var sum = 0;

        for (; num > 0; num /= 10)
            sum += num % 10;
        
        return sum;
    }
}