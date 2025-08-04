public class Solution
{
    public int[] GetSubarrayBeauty(int[] nums, int k, int x)
    {
        var result = new int[nums.Length - k + 1];
        var window = new SortedList<int, int>();

        for (var i = 0; i < nums.Length; i++)
        {
            if (int.IsNegative(nums[i]))
                ExpandWindow(nums[i]);

            if (i >= k && int.IsNegative(nums[i - k]))
                ShrinkWindow(nums[i - k]);

            if (i >= k - 1)
                result[i - k + 1] = GetResult(i);
        }

        return result;

        void ExpandWindow(int num)
        {
            var index = window.IndexOfKey(num);
            if (index >= 0)
                window[num] += 1;
            else
                window[num] = 1;
        }

        void ShrinkWindow(int num)
        {
            window[num] -= 1;
        }

        int GetResult(int i)
        {
            var count = 0;
            for (var index = 0; index < window.Count; index++)
            {
                count += window.GetValueAtIndex(index);
                if (count >= x)
                {
                    return window.GetKeyAtIndex(index);
                    break;
                }
            }

            return 0;
        }
    }
}