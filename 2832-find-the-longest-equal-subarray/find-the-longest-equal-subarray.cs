public class Solution
{
    public int LongestEqualSubarray(IList<int> nums, int k)
    {
        var left = 0;
        var right = nums.Count;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (TryLength(mid))
                left = mid + 1;
            else
                right = mid - 1;
        }

        return right;

        bool TryLength(int length)
        {
            var max = int.MinValue;
            var freq = new Dictionary<int, int>();

            for (var i = 0; i < nums.Count; i++)
            {
                freq.TryAdd(nums[i], 0);
                freq[nums[i]] += 1;

                var j = i - length - k;
                if (j >= 0)
                {
                    freq[nums[j]] -= 1;
                }

                max = Math.Max(max, freq[nums[i]]);

                if (max >= length)
                    return true;
            }

            return false;
        }
    }
}