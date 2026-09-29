public class Solution
{
    public int MaxSubarray(int[] nums)
    {
        var result = 0;
        var freq = new Dictionary<int, int>();

        for (int left = 0, right = 0; right < nums.Length; right++)
        {
            var num = nums[right];

            while (right - left + 1 >= 0 && !CanExpand(num))
            {
                if (--freq[nums[left]] == 0)
                    freq.Remove(nums[left]);

                left += 1;
            }

            freq[num] = freq.GetValueOrDefault(num) + 1;
            result = Math.Max(result, right - left + 1);
        }

        return result;

        bool CanExpand(int num)
        {
            foreach (var key in freq.Keys)
            {
                var m = freq.GetValueOrDefault(num + key);
                var n = freq.GetValueOrDefault(num - key);

                if (m > 0 || n > (key * 2 == num ? 1 : 0))
                    return false;
            }

            return true;
        }
    }
}