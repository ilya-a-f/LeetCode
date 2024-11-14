public class Solution
{
    public int MaxIncreasingSubarrays(IList<int> nums)
    {
        var len = new int[nums.Count];

        for (var i = 0; i < nums.Count; i++)
        {
            if (i > 0 && nums[i - 1] < nums[i])
                len[i] = len[i - 1] + 1;
            else
                len[i] = 1;
        }

        var left = 1;
        var right = nums.Count / 2;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckK(mid))
                left = mid + 1;
            else
                right = mid - 1;
        }

        return right;

        bool CheckK(int k)
        {
            for (int a = 0, b = k; b < nums.Count; a++, b++)
                if (len[a] >= k && len[b] >= k)
                    return true;

            return false;
        }
    }
}