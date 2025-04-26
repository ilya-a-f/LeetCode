public class Solution
{
    public long CountSubarrays(int[] nums, int minK, int maxK)
    {
        var start = 0;
        var result = 0L;

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] < minK || nums[i] > maxK)
            {
                CountSubarrays(nums.AsSpan(start..i));
                start = i + 1;
            }
        }

        CountSubarrays(nums.AsSpan(start..));
        return result;

        void CountSubarrays(ReadOnlySpan<int> nums)
        {
            if (nums.IsEmpty)
                return;
            
            // Console.WriteLine(string.Join(", ", nums.ToArray()));
            
            var min = 0;
            var max = 0;

            for (int left = 0, right = 0; left < nums.Length; left++)
            {
                for (; (min == 0 || max == 0) && right < nums.Length; right++)
                {
                    min += nums[right] == minK ? 1 : 0;
                    max += nums[right] == maxK ? 1 : 0;
                }

                if (min != 0 && max != 0)
                    result += nums.Length - right + 1;

                min -= nums[left] == minK ? 1 : 0;
                max -= nums[left] == maxK ? 1 : 0;
            }
        }
    }
}