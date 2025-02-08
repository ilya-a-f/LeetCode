public class Solution
{
    public int SubarraysDivByK(int[] nums, int k)
    {
        var sum = 0;
        var freq = new int[k];
        freq[0] = 1;

        foreach (var num in nums)
        {
            sum += num;
            var i = (sum % k + k) % k;
            freq[i] += 1;
        }

        var result = 0;
        foreach (var f in freq)
            result += f * (f - 1) / 2;

        return result;
    }
}