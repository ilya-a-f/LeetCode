public class Solution
{
    public int SubarraysDivByK(int[] nums, int k)
    {
        var sum = 0;
        var freq = new int[k];

        foreach (var num in nums)
        {
            sum += num % k + k;
            freq[sum %= k] += 1;
        }

        var res = freq[0];

        foreach (var f in freq)
            res += f * (f - 1) / 2;

        return res;
    }
}