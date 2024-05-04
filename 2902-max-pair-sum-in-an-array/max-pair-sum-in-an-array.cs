public class Solution
{
    public int MaxSum(int[] nums)
    {
        var result = -1;
        var maxSum = new int[10];
        var digit1 = new int[10];
        var digit2 = new int[10];
        Array.Fill(digit1, -1000000000);
        Array.Fill(digit2, -1000000000);

        foreach (var num in nums)
        {
            var max = num.ToString().Max() - '0';
            digit2[max] = Math.Max(digit2[max], Math.Min(digit1[max], num));
            digit1[max] = Math.Max(digit1[max], num);
            maxSum[max] = digit1[max] + digit2[max];
            result = Math.Max(result, maxSum[max]);
        }

        return result;
    }
}