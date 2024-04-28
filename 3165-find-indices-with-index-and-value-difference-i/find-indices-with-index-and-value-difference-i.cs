public class Solution
{
    public int[] FindIndices(int[] nums, int indexDifference, int valueDifference)
    {
        for (var i = 0; i < nums.Length; i++)
        for (var j = 0; j < nums.Length; j++)
        {
            if (Math.Abs(i - j) >= indexDifference &&
                Math.Abs(nums[i] - nums[j]) >= valueDifference)
            {
                return [i, j];
            }
        }

        return [-1, -1];
    }
}