public class Solution
{
    public int MissingNumber(int[] nums)
    {
        Array.Sort(nums);

        var min = 0;
        var max = nums.Length - 1;

        while (min <= max)
        {
            var mid = min + (max - min) / 2;

            if (nums[mid] > mid)
            {
                max = mid - 1;
            }
            else
            {
                min = mid + 1;
            }
        }

        return min;
    }
}