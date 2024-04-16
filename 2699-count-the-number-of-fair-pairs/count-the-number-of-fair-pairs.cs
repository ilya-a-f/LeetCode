public class Solution
{
    public long CountFairPairs(int[] nums, int lower, int upper)
    {
        Array.Sort(nums);

        var result = 0L;

        for (var i = 0; i < nums.Length; i++)
        {
            var numLo = lower - nums[i];
            var numHi = upper - nums[i];
            var i1 = FindIndex(nums, i + 1, num => num >= numLo);
            var i2 = FindIndex(nums, i + 1, num => num > numHi);
            result += i2 - i1;
        }

        return result;
    }

    public int FindIndex(int[] nums, int left, Predicate<int> predicate)
    {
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