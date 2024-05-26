public class Solution
{
    public int LongestEqualSubarray(IList<int> nums, int k)
    {
        var left = 0;
        var right = nums.Count;
        var freq = new int[nums.Count + 1];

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
            Array.Clear(freq);
            var max = int.MinValue;

            for (var i = 0; i < nums.Count; i++)
            {
                freq[nums[i]] += 1;

                if (i - length - k >= 0)
                    freq[nums[i - length - k]] -= 1;

                max = Math.Max(max, freq[nums[i]]);

                if (max >= length)
                    return true;
            }

            return false;
        }
    }
}