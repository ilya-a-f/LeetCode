public class Solution
{
    public int MostFrequent(int[] nums, int key)
    {
        var max = 0;
        var result = 0;
        var freq = new Dictionary<int, int>();

        for (var i = 1; i < nums.Length; i++)
        {
            if (nums[i - 1] == key)
            {
                var target = nums[i];
                freq.TryAdd(target, 0);
                freq[target] += 1;

                if (freq[target] >= max)
                {
                    max = freq[target];
                    result = target;
                }
            }
        }

        return result;
    }
}