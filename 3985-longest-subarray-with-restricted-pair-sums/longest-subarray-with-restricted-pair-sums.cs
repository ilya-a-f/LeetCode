public class Solution
{
    public int MaxSubarray(int[] nums)
    {
        var result = 0;
        var freq = new Dictionary<int, int>();

        for (int left = 0, right = 0; right < nums.Length; right++)
        {
            var count = CountInvalidPairs(nums[right]);
            freq.TryAdd(nums[right], 0);
            freq[nums[right]] += 1;

            for (; count > 0; left++)
            {
                if (--freq[nums[left]] == 0)
                    freq.Remove(nums[left]);

                count -= CountInvalidPairs(nums[left]);
            }

            result = Math.Max(result, right - left + 1);
        }

        return result;

        int CountInvalidPairs(int num)
        {
            var count = 0;

            foreach (var (a, f) in freq)
            {
                count += f * GetCount(a, num - a);
                count += f * GetCount(a, a - num);
                count += f * GetCount(a, a + num);
            }

            return count;

            int GetCount(int a, int b)
            {
                var c = freq.GetValueOrDefault(b);
                c = (a == b) ? c - 1 : c;
                return Math.Max(c, 0);
            }
        }
    }
}