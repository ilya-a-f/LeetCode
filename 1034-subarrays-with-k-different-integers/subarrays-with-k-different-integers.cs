public class Solution
{
    public int SubarraysWithKDistinct(int[] nums, int k)
    {
        var result = 0;
        var freq1 = new Dictionary<int, int>();
        var freq2 = new Dictionary<int, int>();
        var beg1 = 0;
        var beg2 = 0;

        for (var end = 0; end < nums.Length; end++)
        {
            var num = nums[end];
            freq1.TryAdd(num, 0);
            freq2.TryAdd(num, 0);
            freq1[num] += 1;
            freq2[num] += 1;

            while (freq1.Count > k)
            {
                var num1 = nums[beg1++];
                if (--freq1[num1] == 0)
                    freq1.Remove(num1);
            }

            while (freq2.Count >= k)
            {
                var num2 = nums[beg2++];
                if (--freq2[num2] == 0)
                    freq2.Remove(num2);
            }

            result += beg2 - beg1;
        }

        return result;
    }
}