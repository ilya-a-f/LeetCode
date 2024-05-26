public class Solution
{
    public int MinLengthAfterRemovals(IList<int> nums)
    {
        var left = 0;
        var right = nums.Count - 1;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CanRemoveKPairs(mid))
                left = mid + 1;
            else
                right = mid - 1;
        }

        return nums.Count - right * 2;

        bool CanRemoveKPairs(int k)
        {
            if (k > nums.Count / 2)
                return false;

            for (var i = 0; i < k; i++)
                if (nums[i] >= nums[nums.Count - k + i])
                    return false;

            return true;
        }
    }
}