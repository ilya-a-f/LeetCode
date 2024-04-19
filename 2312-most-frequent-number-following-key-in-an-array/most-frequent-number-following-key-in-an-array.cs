public class Solution
{
    public int MostFrequent(int[] nums, int key)
    {
        var count = 0;
        var result = 0;
        var freq = new Dictionary<int, int>();

        for (var i = 1; i < nums.Length; i++)
        {
            var target = nums[i];

            if (nums[i - 1] == key)
            {
                freq.TryAdd(target, 0);
                freq[target] += 1;

                if (freq[target] >= count)
                {
                    count = freq[target];
                    result = target;
                }
            }
        }

        return result;
    }
}