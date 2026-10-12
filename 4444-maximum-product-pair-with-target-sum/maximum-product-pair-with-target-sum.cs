public class Solution
{
    public int[] MaxProductPair(int[] nums, int target)
    {
        var n = nums.Length;
        var indices = new int[n];

        for (var i = 0; i < n; i++)
            indices[i] = i;

        Array.Sort(nums, indices);

        var left = 0;
        var right = n - 1;
        var result = new[] {-1, -1};
        var product = int.MinValue;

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

            if (product < nums[left] * nums[right])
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