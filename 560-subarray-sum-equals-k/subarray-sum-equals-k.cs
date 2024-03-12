public class Solution
{
    public int SubarraySum(int[] nums, int k)
    {
        var result = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            var sum = 0;

            for (var j = i; j < nums.Length; j++)
            {
                sum += nums[j];

                if (sum == k)
                {
                    result += 1;
                }
            }
        }

        return result;
    }
}