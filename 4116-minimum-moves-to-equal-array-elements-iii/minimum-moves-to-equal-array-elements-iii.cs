public class Solution
{
    public int MinMoves(int[] nums)
    {
        var res = 0;
        var max = nums[0];

        for (var i = 1; i < nums.Length; i++)
        {
            if (nums[i] < max)
            {
                res += max - nums[i];
            }
            else if (max < nums[i])
            {
                res += i * (nums[i] - max);
                max = nums[i];
            }
        }

        return res;
    }
}