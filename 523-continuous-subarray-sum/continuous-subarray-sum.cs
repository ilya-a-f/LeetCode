public class Solution
{
    public bool CheckSubarraySum(int[] nums, int k)
    {
        var sum = 0;
        var dict = new Dictionary<int, int>();

        for (var i = 0; i < nums.Length; i++)
        {
            sum += nums[i] % k;
            var rem = sum % k;

            if (rem == 0 && i > 0)
                return true;

            if (!dict.TryAdd(rem, i) && i - dict[rem] > 1)
                return true;
        }

        return false;
    }
}