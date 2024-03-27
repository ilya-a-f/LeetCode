public class Solution
{
    public int[] LeftRightDifference(int[] nums)
    {
        var leftSum = 0;
        var rightSum = nums.Sum();

        foreach (ref var num in nums.AsSpan())
        {
            leftSum += num;
            rightSum -= num;
            num = Math.Abs(leftSum - rightSum - num);
        }

        return nums;
    }
}