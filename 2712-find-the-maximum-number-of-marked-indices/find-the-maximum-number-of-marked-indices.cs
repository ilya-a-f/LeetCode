public class Solution
{
    public int MaxNumOfMarkedIndices(int[] nums)
    {
        Array.Sort(nums);

        var left = 0;
        var right = nums.Length / 2;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CanMarkKPairs(nums, mid))
                left = mid + 1;
            else
                right = mid - 1;
        }

        return right * 2;
    }

    public bool CanMarkKPairs(IList<int> nums, int k)
    {
        for (var i = 0; i < k; i++)
            if (nums[i] * 2 > nums[nums.Count - k + i])
                return false;

        return true;
    }
}