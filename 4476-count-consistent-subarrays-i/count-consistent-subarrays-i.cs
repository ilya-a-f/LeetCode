public class Solution
{
    public int CountConsistent(int[] nums)
    {
        var result = 0;
        var n = nums.Length;

        for (var i = 0; i < n; i++)
        {
            var and = nums[i];
            var min = nums[i];

            for (var j = i; j < n; j++)
            {
                and &= nums[j];
                min = Math.Min(nums[j], min);
                result += min == and ? 1 : 0;
            }
        }

        return result;
    }
}