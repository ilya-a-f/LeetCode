public class Solution
{
    public int MinimizeSum(int[] nums)
    {
        Array.Sort(nums);

        var op1 = nums[nums.Length - 1] - nums[2];
        var op2 = nums[nums.Length - 2] - nums[1];
        var op3 = nums[nums.Length - 3] - nums[0];
        return Math.Min(op1, Math.Min(op2, op3));
    }
}