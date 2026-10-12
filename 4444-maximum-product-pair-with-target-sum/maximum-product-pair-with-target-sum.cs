public class Solution
{
    public int[] MaxProductPair(int[] nums, int target)
    {
        var left = 0;
        var right = nums.Length - 1;
        var result = new[] { -1, -1 };
        Span<int> keys = stackalloc int[nums.Length];

        for (var i = 0; i < nums.Length; i++)
            keys[i] = i;

        nums.Sort(keys);

        while (left < right && nums[left] != nums[right])
        {
            if (nums[left] + nums[right] == target)
                result = [keys[right--], keys[left++]];
            else if (nums[left] + nums[right] > target)
                right--;
            else if (nums[left] + nums[right] < target)
                left++;
        }

        return result;
    }
}