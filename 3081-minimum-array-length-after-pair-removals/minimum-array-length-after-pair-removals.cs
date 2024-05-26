public class Solution
{
    public int MinLengthAfterRemovals(IList<int> nums)
    {
        var result = nums.Count;
        var index = nums.Count - nums.Count / 2;

        for (var i = 0; i < nums.Count / 2; i++)
        {
            index = FindNextGreater(nums, nums[i], startFrom: index);

            if (index == nums.Count)
                break;

            result -= 2;
            index += 1;
        }

        return result;
    }

    public int FindNextGreater(IList<int> nums, int num, int startFrom)
    {
        var left = startFrom;
        var right = nums.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (nums[mid] > num)
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}