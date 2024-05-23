public class Solution
{
    public int FindMin(int[] nums)
    {
        var left = 0;
        var right = nums.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var num = nums[mid];

            if (num >= nums[0] && num > nums[^1])
                left = mid + 1;
            else
                right = mid;
        }

        return nums[left];
    }
}