public class Solution
{
    public int RangeSum(int[] nums, int n, int left, int right)
    {
        var sum = 0;
        var sums = new List<int>(n * (n + 1) / 2);

        for (var i = 0; i < nums.Length; i++, sum = 0)
        for (var j = i; j < nums.Length; j++)
            sums.Add(sum += nums[j]);

        sums.Sort();
        var result = 0L;

        for (var i = left - 1; i < right; i++)
            result += sums[i];

        return (int)(result % 1_000_000_007);
    }
}