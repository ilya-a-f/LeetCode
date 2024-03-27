public class Solution
{
    public int[] LeftRightDifference(int[] nums)
    {
        
        var leftSum = 0;
        var rightSum = 0;
        var span = nums.AsSpan();
        foreach (var num in span)
        {
            rightSum += num;
        }

        foreach (ref var num in span)
        {
            leftSum += num;
            rightSum -= num;
            num = Math.Abs(leftSum - rightSum - num);
        }

        return nums;
    }
}