public class Solution
{
    public int SubarraySum(int[] nums)
    {
        var result = 0;
        var prefix = new int[nums.Length + 1];

        for (var i = 0; i < nums.Length; i++)
            prefix[i + 1] = prefix[i] + nums[i];

        for (var i = 0; i < nums.Length; i++)
        {
            var j = Math.Max(0, i - nums[i]);
            result += prefix[i + 1] - prefix[j];
        }

        return result;        
    }
}