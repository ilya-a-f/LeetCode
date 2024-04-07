public class Solution
{
    public int[] SearchRange(int[] nums, int target)
    {
        var i1 = FindIndex(nums, num => num >= target);
        var i2 = FindIndex(nums, num => num >  target);

        return (i1 < nums.Length && nums[i1] == target) ? [i1, i2 - 1] : [-1, -1];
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