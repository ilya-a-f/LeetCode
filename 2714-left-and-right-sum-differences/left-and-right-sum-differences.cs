public class Solution
{
    public int[] LeftRightDifference(int[] nums)
    {
        var leftSum = 0;
        var rightSum = nums.Sum();
        var answer = new List<int>();

        foreach (var num in nums)
        {
            rightSum -= num;
            answer.Add(Math.Abs(leftSum - rightSum));
            leftSum += num;
        }

        return answer.ToArray();               
    }
}