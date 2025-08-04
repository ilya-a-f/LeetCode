public class Solution
{
    public int[] GetSubarrayBeauty(int[] nums, int k, int x)
    {
        var result = new int[nums.Length - k + 1];
        var freq = new List<int>();

        for (var i = 0; i < nums.Length; i++)
        {
            if (int.IsNegative(nums[i]))
            {
                var index = freq.BinarySearch(nums[i]);
                index = index < 0 ? ~index : index;
                freq.Insert(index, nums[i]);
            }

            if (i >= k && int.IsNegative(nums[i - k]))
                freq.Remove(nums[i - k]);

            if (i >= k - 1 && freq.Count >= x)
                result[i - k + 1] = freq[x - 1];
        }

        return result;
    }
}