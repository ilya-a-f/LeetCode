public class Solution
{
    public int MissingElement(int[] nums, int k)
    {
        var left = 0;
        var right = nums.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (nums[mid] - nums[0] - mid < k)
                left = mid + 1;
            else
                right = mid;
        }

        var i = left - 1;
        var missing = nums[i] - nums[0] - i;
        var need = k - missing;
        return nums[i] + need;
    }
}