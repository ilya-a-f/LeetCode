public class Solution
{
    public bool CheckSubarraySum(int[] nums, int k)
    {
        var sum = 0;
        var dict = new Dictionary<int, int>();
        dict[0] = -1;

        for (var i = 0; i < nums.Length; i++)
        {
            sum += nums[i];
            sum %= k;

            if (!dict.TryAdd(sum, i) && i - dict[sum] >= 2)
                return true;
        }

        return false;
    }
}