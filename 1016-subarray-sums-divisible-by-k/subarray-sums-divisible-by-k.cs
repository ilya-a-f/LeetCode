public class Solution
{
    public int SubarraysDivByK(int[] nums, int k)
    {
        var sum = 0;
        var result = 0;
        var dict = new Dictionary<int, int>();
        dict[0] = 1;

        foreach (var num in nums)
        {
            sum += num % k;
            sum += k;
            sum %= k;

            dict.TryAdd(sum, 0);
            result += dict[sum];
            dict[sum] += 1;
        }

        return result;
    }
}