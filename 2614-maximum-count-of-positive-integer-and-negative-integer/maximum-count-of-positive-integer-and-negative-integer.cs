public class Solution
{
    public int MaximumCount(int[] nums)
    {
        var indexP = BinarySearch(nums, num => num > 0);
        var indexPZ = BinarySearch(nums, num => num >= 0);
        return Math.Max(indexPZ, nums.Length - indexP);
    }

    public int BinarySearch(int[] nums, Func<int, bool> predicate)
    {
        var left = 0;
        var right = nums.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (predicate(nums[mid]))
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