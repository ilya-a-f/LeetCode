using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int MaxSubarrayLength(int[] nums, int k)
    {
        var result = 0;
        var freq = new Dictionary<int, int>();

        for (int beg = 0, end = 0; end < nums.Length; end++)
        {
            ref var curr = ref GetValueRefOrAddDefault(freq, nums[end], out _);
            curr += 1;

            for (var prev = nums[beg]; curr > k; prev = nums[++beg])
            {
                if (--GetValueRefOrAddDefault(freq, prev, out _) == 0)
                    freq.Remove(prev);
            }

            result = Math.Max(result, end - beg + 1);
        }

        return result;
    }
}