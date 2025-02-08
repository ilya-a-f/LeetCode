public class Solution
{
    public int SubarraysDivByK(int[] nums, int k)
    {
        var sum = 0;
        var result = 0;
        var freq = new int[k];
        freq[0] = 1;

        foreach (var num in nums)
        {
            sum += num;
            var i = (sum % k + k) % k;
            freq[i]++;
        }

        return freq.Sum(f => f * (f - 1) / 2);
    }
}