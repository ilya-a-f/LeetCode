public class Solution
{
    public int MinLengthAfterRemovals(IList<int> nums)
    {
        var index = nums.Count / 2;
        var result = nums.Count;

        for (var i = 0; i < nums.Count / 2; i++)
        {
            if (FindNextGreater(nums, nums[i], ref index))
            {
                result -= 2;
                index += 1;
            }
        }

        return result;
    }

    public bool FindNextGreater(IList<int> nums, int num, ref int left)
    {
        var right = nums.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (nums[mid] > num)
                right = mid;
            else
                left = mid + 1;
        }

        return left != nums.Count;
    }
}