public class Solution
{
    public int[] GetSubarrayBeauty(int[] nums, int k, int x)
    {
        var result = new int[nums.Length - k + 1];
        var freq = new SortedDictionary<int, int>();

        for (var i = 0; i < nums.Length; i++)
        {
            if (int.IsNegative(nums[i]))
                freq[nums[i]] = freq.GetValueOrDefault(nums[i]) + 1;

            if (i >= k && int.IsNegative(nums[i - k]))
                freq[nums[i - k]] -= 1;

            if (i >= k - 1)
            {
                var count = 0;
                foreach (var (num, f) in freq)
                {
                    if ((count += f) >= x)
                    {
                        result[i - k + 1] = num;
                        break;
                    }
                }
            }
        }

        return result;
    }
}