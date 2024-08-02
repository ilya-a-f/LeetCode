public class Solution
{
    public int MinSwaps(int[] nums)
    {
        var cur = 0;
        var sum = nums.Sum();

        var max = Enumerable.Range(0, nums.Length + sum).Max(i =>
        {
            cur -= nums.ElementAtOrDefault(i - sum);
            cur += nums[i % nums.Length];
            return cur;
        });

        return sum - max;
    }
}