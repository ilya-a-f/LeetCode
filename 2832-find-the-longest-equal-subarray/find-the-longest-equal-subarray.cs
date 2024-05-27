public class Solution
{
    public int LongestEqualSubarray(IList<int> nums, int k)
    {
        var max = nums.Max();
        var left = 0;
        var right = nums.Count;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckLength(mid))
                left = mid + 1;
            else
                right = mid - 1;
        }

        return right;

        bool CheckLength(int length)
        {
            var freq = new int[max + 1];

            for (var i = 0; i < nums.Count; i++)
            {
                freq[nums[i]] += 1;

                if (i - length - k >= 0)
                    freq[nums[i - length - k]] -= 1;

                if (freq[nums[i]] >= length)
                    return true;
            }

            return false;
        }
    }
}