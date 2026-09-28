public class Solution
{
    public int MaxSubarray(int[] nums)
    {
        var result = 0;
        var freq = new Dictionary<int, int>();

        for (int left = 0, right = 0; right < nums.Length; right++)
        {
            while (!PossibleToAdd(nums[right]))
            {
                if (--freq[nums[left]] == 0)
                    freq.Remove(nums[left]);

                left += 1;
            }

            freq.TryAdd(nums[right], 0);
            freq[nums[right]] += 1;
            result = Math.Max(result, right - left + 1);
        }

        return result;

        bool PossibleToAdd(int num)
        {
            var count = 0;

            foreach (var (a, f) in freq)
            {
                count += f * GetCount(a, num - a);
                count += f * GetCount(a, a - num);
                count += f * GetCount(a, a + num);
            }

            return count == 0;

            int GetCount(int a, int b)
            {
                var c = freq.GetValueOrDefault(b);
                return (a == b) ? c - 1 : c;
            }
        }
    }
}