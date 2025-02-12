public class Solution
{
    public int MaximumSum(int[] nums)
    {
        var result = -1;
        var dict = new Dictionary<int, int>();

        foreach (var num in nums)
        {
            var sum = num.ToString().Sum(c => c - '0');
            var prev = dict.GetValueOrDefault(sum, int.MinValue);
            result = Math.Max(result, prev + num);
            dict[sum] = Math.Max(prev, num);
        }

        return result;
    }

    public int SumOfDigits(int num)
    {
        var sum = 0;

        while (num > 0)
        {
            sum += num % 10;
            num /= 10;
        }

        return sum;
    }
}