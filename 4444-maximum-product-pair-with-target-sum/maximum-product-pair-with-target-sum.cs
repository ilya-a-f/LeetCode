public class Solution
{
    public int[] MaxProductPair(int[] nums, int target)
    {
        var product = int.MinValue;
        var result = new int[] { -1, -1 };

        for (var i = 0; i < nums.Length; i++)
        for (var j = 0; j < nums.Length; j++)
        {
            if (i == j)
                continue;

            if (nums[i] + nums[j] == target && nums[i] > nums[j])
            {
                if (nums[i] * nums[j] > product)
                {
                    product = nums[i] * nums[j];
                    result = [i, j];
                }
            }
        }

        return result;
    }
}