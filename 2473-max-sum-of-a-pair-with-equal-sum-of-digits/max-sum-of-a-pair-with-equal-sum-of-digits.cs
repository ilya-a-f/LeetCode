public class Solution
{
    public int MaximumSum(int[] nums)
    {
        var result = -1;
        var dict = new Dictionary<int, int>();

        foreach (var num in nums)
        {
            var sum = SumOfDigits(num);

            if (!dict.TryAdd(sum, num))
            {
                result = Math.Max(num + dict[sum], result);
                dict[sum] = Math.Max(num, dict[sum]);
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