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

/*
            if (sum == 0 && i > 0)
                return true;
*/

/*
            if (nums[i] == 0 && i > 0 && nums[i - 1] == 0)
                return true;
*/

            if (dict.TryGetValue(sum, out var j))
            {
                if (i - j >= 2)
                    return true;
            }
            else
                dict[sum] = i;
        }

        return false;
    }
}