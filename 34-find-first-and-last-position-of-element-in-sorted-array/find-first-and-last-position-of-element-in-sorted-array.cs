public class Solution
{
    public int[] SearchRange(int[] nums, int target)
    {
        var beg = FindIndex(nums, num => num >= target);
        var end = FindIndex(nums, num => num >  target);
        var found = beg < nums.Length && nums[beg] == target;
        return found ? [beg, end - 1] : [-1, -1];
    }

    public int FindIndex(int[] nums, Predicate<int> predicate)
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