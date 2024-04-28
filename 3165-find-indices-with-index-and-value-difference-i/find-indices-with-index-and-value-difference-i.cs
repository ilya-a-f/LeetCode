public class Solution
{
    public int[] FindIndices(int[] nums, int indexDifference, int valueDifference)
    {
        for (var i = 0; i < nums.Length - indexDifference; i++)
        for (var j = i + indexDifference; j < nums.Length; j++)
        {
            if (Math.Abs(nums[i] - nums[j]) >= valueDifference)
                return [i, j];
        }

        return [-1, -1];
    }
}