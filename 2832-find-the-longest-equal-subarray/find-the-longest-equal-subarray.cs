public class Solution
{
    public int LongestEqualSubarray(IList<int> nums, int k)
    {
        var left = 0;
        var right = nums.Count;
        var freq = new int[nums.Max() + 1];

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