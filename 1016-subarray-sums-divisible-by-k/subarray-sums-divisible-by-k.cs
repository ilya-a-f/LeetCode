public class Solution
{
    public int SubarraysDivByK(int[] nums, int k)
    {
        var sum = 0;
        var result = 0;
        var dict = new Dictionary<int, int>(k);
        dict[0] = 1;

        foreach (var num in nums)
        {
            sum += num % k;
            sum += k;
            sum %= k;

            var count = dict.GetValueOrDefault(sum);
            result += count;
            dict[sum] = count + 1;
        }

        return result;
    }
}