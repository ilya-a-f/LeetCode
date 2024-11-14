public class Solution
{
    public int MaxIncreasingSubarrays(IList<int> nums)
    {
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
            int lenA = 0, lenB = 0;
            int? prevA = null, prevB = null;

            for (int a = 0, b = k; b < nums.Count; a++, b++)
            {
                lenA = prevA < (prevA = nums[a]) ? lenA + 1 : 1;
                lenB = prevB < (prevB = nums[b]) ? lenB + 1 : 1;

                if (lenA >= k && lenB >= k)
                    return true;
            }

            return false;
        }
    }
}