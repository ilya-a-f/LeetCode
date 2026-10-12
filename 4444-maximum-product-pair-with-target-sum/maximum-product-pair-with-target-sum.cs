public class Solution
{
    public int[] MaxProductPair(int[] nums, int target)
    {
        var left = 0;
        var right = nums.Length - 1;
        var result = new[] { -1, -1 };
        var indices = new int[nums.Length];

        for (var i = 0; i < nums.Length; i++)
            indices[i] = i;

        Array.Sort(nums, indices);

        while (left < right && nums[left] != nums[right])
        {
            if (nums[left] + nums[right] > target)
            {
                right--;
                continue;
            }

            if (nums[left] + nums[right] < target)
            {
                left++;
                continue;
            }

            var i = indices[right--];
            var j = indices[left++];
            result = [i, j];
        }

        return result;
    }
}