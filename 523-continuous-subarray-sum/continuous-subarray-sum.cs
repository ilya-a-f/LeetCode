public class Solution
{
    public bool CheckSubarraySum(int[] nums, int k)
    {
        var sum = 0;
        var dict = new Dictionary<int, int>(nums.Length);

        for (var i = 0; i < nums.Length; i++)
        {
            sum = (sum + nums[i]) % k;
            dict.TryAdd(sum, i);

            if (sum == 0 && i >= 1)
                return true;

            if (i - dict[sum] >= 2)
                return true;
        }

        return false;
    }
}