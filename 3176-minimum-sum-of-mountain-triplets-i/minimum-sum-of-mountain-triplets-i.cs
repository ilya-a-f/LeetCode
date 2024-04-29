public class Solution
{
    public int MinimumSum(int[] nums)
    {
        var result = int.MaxValue;

        for (var i =     0; i < nums.Length - 2; i++)
        for (var j = i + 1; j < nums.Length - 1; j++)
        for (var k = j + 1; k < nums.Length - 0; k++)
        {
            if (nums[i] < nums[j] && nums[j] > nums[k])
            {
                result = Math.Min(result, nums[i] + nums[j] + nums[k]);
            }
        }

        return result == int.MaxValue ? -1 : result;
    }
}