public class Solution
{
    public int MissingNumber(int[] nums)
    {
        Array.Sort(nums);

        var left = 0;
        var right = nums.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (nums[mid] > mid)
            {
                right = mid;
            }
            else
            {
                left = mid + 1;
            }
        }

        return left;
    }
}