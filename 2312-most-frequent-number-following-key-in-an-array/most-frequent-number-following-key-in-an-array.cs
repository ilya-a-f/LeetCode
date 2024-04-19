public class Solution
{
    public int MostFrequent(int[] nums, int key)
    {
        var result = 0;
        var freq = new Dictionary<int, int>();
        freq.Add(result, 0);

        for (var i = 1; i < nums.Length; i++)
        {
            if (nums[i - 1] != key)
                continue;

            var target = nums[i];
            freq.TryAdd(target, 0);
            freq[target] += 1;

            if (freq[target] > freq[result])
                result = target;
        }

        return result;
    }
}