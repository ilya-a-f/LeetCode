public class Solution
{
    public int[] LeftRightDifference(int[] nums)
    {
        var leftSum = 0;
        var rightSum = nums.Sum();

        return Array.ConvertAll(nums, num =>
        {
            leftSum += num;
            rightSum -= num;
            return Math.Abs(leftSum - rightSum - num);
        });
    }
}