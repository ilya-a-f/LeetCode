public class Solution
{
    public int MaxSum(int[] nums)
    {
        var result = -1;
        int[] maxinums = [..Enumerable.Repeat(int.MinValue, 10)];

        foreach (var num in nums)
        {
            var i = num.ToString().Max() - '0';
            result = Math.Max(result, num + maxinums[i]);
            maxinums[i] = Math.Max(num, maxinums[i]);
        }

        return result;
    }
}