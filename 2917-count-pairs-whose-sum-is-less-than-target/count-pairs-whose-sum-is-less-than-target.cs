public class Solution
{
    public int CountPairs(IList<int> nums, int target)
    {
        nums = nums.Order().ToList();

        return Enumerable.Range(0, nums.Count).Sum(i =>
        {
            var j = nums.BinarySearch(target - nums[i], i + 1);
            return j - i - 1;
        });
    }
}

public static class Extensions
{
    public static int BinarySearch(this IList<int> list, int target, int start)
    {
        var left = start;
        var right = list.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (list[mid] >= target)
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}