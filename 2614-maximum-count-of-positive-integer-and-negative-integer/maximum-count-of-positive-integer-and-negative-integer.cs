public class Solution
{
    public int MaximumCount(int[] nums)
    {
        var index1 = Search(nums, num => num >= 0);
        var index2 = Search(nums, num => num > 0);
        return Math.Max(index1, nums.Length - index2);
    }

    public int Search(int[] nums, Func<int, bool> predicate)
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