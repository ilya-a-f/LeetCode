public class Solution
{
    public int SubarraysDivByK(int[] nums, int k)
    {
        var sum = 0;
        var result = 0;
        Span<int> freq = k < 10 ? stackalloc int[k] : new int[k];
        freq[0] = 1;

        foreach (var num in nums)
        {
            sum = (sum + num) % k;
            sum += sum < 0 ? k : 0;
            result += freq[sum]++;
        }

        return result;
    }
}