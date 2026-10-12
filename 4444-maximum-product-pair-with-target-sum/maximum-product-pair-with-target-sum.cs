public class Solution
{
    public int[] MaxProductPair(int[] nums, int target)
    {
        var result = new int[] { -1, -1 };
        var resultProduct = int.MinValue;

        for (var i = 0; i < nums.Length; i++)
        for (var j = 0; j < nums.Length; j++)
        {
            if (i == j)
                continue;

            if (nums[i] + nums[j] == target && nums[i] > nums[j])
            {
                if (nums[i] * nums[j] > resultProduct)
                {
                    result = [i, j];
                    resultProduct = nums[i] * nums[j];
                }
            }
        }

        return result;
    }
}