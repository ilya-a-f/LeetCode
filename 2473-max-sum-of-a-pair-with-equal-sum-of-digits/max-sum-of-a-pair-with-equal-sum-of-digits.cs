public class Solution
{
    public int MaximumSum(int[] nums)
    {
        var result = -1;
        const int MaxSum = 100;
        var dict = new int[MaxSum];
        Array.Fill(dict, int.MinValue);

        foreach (var num in nums)
        {
            var sum = SumOfDigits(num);
            result = Math.Max(result, dict[sum] + num);
            dict[sum] = Math.Max(dict[sum], num);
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