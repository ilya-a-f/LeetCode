public class Solution
{
    public int[] MaxProductPair(int[] nums, int target)
    {
        var indices = Enumerable.Range(0, nums.Length).ToArray();
        Array.Sort(nums, indices);

        int[] result = [-1, -1];
        int product = int.MinValue;

        var left = 0;
        var right = nums.Length - 1;

        while (left < right && nums[left] != nums[right])
        {
            if (nums[left] + nums[right] > target)
            {
                right -= 1;
                continue;
            }

            if (nums[left] + nums[right] < target)
            {
                left += 1;
                continue;
            }

            if (nums[left] * nums[right] > product)
            {
                product = nums[left] * nums[right];
                result = [indices[right], indices[left]];
            }

            right -= 1;
            left += 1;
        }

        return result;
    }
}