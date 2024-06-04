public class Solution
{
    public int CountPairs(IList<int> nums, int target)
    {
        nums = nums.Order().ToList();

        var result = 0;

        for (var i = 0; i < nums.Count; i++)
        {
            var j = nums.BinarySearch(target - nums[i], startFrom: i + 1);
            result += j - i - 1;
        }

        return result;
    }
}

public static class Extensions
{
    public static int BinarySearch(this IList<int> list, int target, int startFrom)
    {
        var left = startFrom;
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