public class Solution
{
    public bool CheckSubarraySum(int[] nums, int k)
    {
        var sum = 0;
        var dict = new Dictionary<int, int>();

        for (var i = 0; i < nums.Length; i++)
        {
            sum = (sum + nums[i] % k) % k;

            if (sum == 0 && i > 0)
                return true;

            if (!dict.TryAdd(sum, i) && i - dict[sum] > 1)
                return true;
        }

        return false;
    }
}