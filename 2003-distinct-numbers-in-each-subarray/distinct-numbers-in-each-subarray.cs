public class Solution
{
    public int[] DistinctNumbers(int[] nums, int k)
    {
        var freq = new Dictionary<int, int>();
        var result = new int[nums.Length - k + 1];
        var distinct = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            freq.TryAdd(nums[i], 0);

            if (freq[nums[i]]++ == 0)
                distinct += 1;

            if (i - k >= 0 && --freq[nums[i - k]] == 0)
                distinct -= 1;

            if (i - k + 1 >= 0)
                result[i - k + 1] = distinct;
        }

        return result;
    }
}