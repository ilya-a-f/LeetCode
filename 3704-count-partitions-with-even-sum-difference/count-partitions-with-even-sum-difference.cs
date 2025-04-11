public class Solution
{
    public int CountPartitions(int[] nums)
    {
        var sum = nums.Sum();
        return nums.Take(nums.Length - 1).Count(n => (sum -= 2 * n) % 2 == 0);
    }
}