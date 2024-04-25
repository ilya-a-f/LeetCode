public class Solution
{
    public int FindMiddleIndex(int[] nums)
    {
        var leftSum = 0;
        var sum = nums.Sum();
        return Enumerable.Range(0, nums.Length)
            .FirstOrDefault(i => (sum - nums[i] - leftSum + nums[i]) == (leftSum += nums[i]), -1);
    }
}