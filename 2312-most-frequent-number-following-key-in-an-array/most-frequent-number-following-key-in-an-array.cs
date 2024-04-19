public class Solution
{
    public int MostFrequent(int[] nums, int key)
    {
        var max = 0;
        var result = 0;
        var freq = new Dictionary<int, int>();

        for (var i = 1; i < nums.Length; i++)
        {
            var target = nums[i];

            if (nums[i - 1] != key)
                continue;
            
            freq.TryAdd(target, 0);

            if (freq[target]++ == max)
            {
                max = freq[target];
                result = target;
            }
        }

        return result;
    }
}