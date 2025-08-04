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
                window.TryAdd(nums[i], 0);
                window[nums[i]] += 1;
            }

            if (i >= k && int.IsNegative(nums[i - k]))
                window[nums[i - k]] -= 1;

            if (i >= k - 1)
            {
                result[i - k + 1] = GetResult(window, x);
            }
        }

        return result;
    }

    static int GetResult(SortedList<int, int> window, int x)
    {
        var count = 0;

        foreach (var (num, f) in window)
        {
            if ((count += f) >= x)
            {
                return num;
                break;
            }
        }

        return 0;
    }
}