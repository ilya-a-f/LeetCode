public class Solution
{
    public int[] GetSubarrayBeauty(int[] nums, int k, int x)
    {
        var result = new int[nums.Length - k + 1];
        var window = new SortedList<int, int>();

        for (var i = 0; i < nums.Length; i++)
        {
            if (int.IsNegative(nums[i]))
            {
                var index = window.IndexOfKey(nums[i]);
                if (index >= 0)
                    window[nums[i]] += 1;
                else
                    window[nums[i]] = 1;
            }

            if (i >= k && int.IsNegative(nums[i - k]))
                window[nums[i - k]] -= 1;

            if (i >= k - 1)
            {
                var count = 0;
                for (var index = 0; index < window.Count; index++)
                {
                    count += window.GetValueAtIndex(index);
                    if (count >= x)
                    {
                        result[i - k + 1] = window.GetKeyAtIndex(index);
                        break;
                    }
                }
            }
        }

        return result;
    }
}