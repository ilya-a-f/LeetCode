public class Solution
{
    public long CountFairPairs(int[] nums, int lower, int upper)
    {
        var result = 0L;
        Array.Sort(nums);

        for (var i = 0; i < nums.Length; i++)
        {
            var i1 = FindIndex(nums, i, num => num >= lower - nums[i]);
            var i2 = FindIndex(nums, i, num => num >  upper - nums[i]);
            result += i2 - i1;
        }

        return result;
    }

    public int FindIndex(int[] nums, int start, Predicate<int> predicate)
    {
        var left = start + 1;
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