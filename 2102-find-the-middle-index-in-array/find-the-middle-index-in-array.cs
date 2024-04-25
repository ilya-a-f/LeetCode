public class Solution
{
    public int FindMiddleIndex(int[] nums)
    {
        var leftSum = 0;
        var totalSum = nums.Sum();
        return Enumerable.Range(0, nums.Length)
            .FirstOrDefault(i => totalSum - leftSum == (leftSum += nums[i]), -1);
    }
}